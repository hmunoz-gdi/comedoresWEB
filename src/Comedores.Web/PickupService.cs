using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
namespace Comedores.Web;
public record PickupInput(Guid RequestId,string CollectorNumber,List<string> Numbers,string? ServiceType=null,int? RoomId=null,string? ConfirmedType=null,Dictionary<string,int>? ConfirmedCounts=null,int OwnQuantity=1,DateOnly? ServiceDate=null);
public record PickupWarning(string Number,string Name,int Count);
public record PickupResult(bool Ok,string Message,bool NeedsConfirmation=false,string? ServiceType=null,List<PickupWarning>? Warnings=null,bool LimitReached=false);
public class PickupService(AppDb db,MealService meals) {
 public async Task<PickupResult> RegisterAsync(ClaimsPrincipal user,string ip,PickupInput input) {
  if(!AccessProfiles.Services(user))return new(false,"Tu perfil no permite registrar servicios.");
  var denied=await meals.OperatorAccessErrorAsync(user,ip);if(denied!=null)return new(false,denied);
  if(input.RequestId==Guid.Empty||!EmployeeNumber.IsValid(input.CollectorNumber)||input.Numbers==null||input.Numbers.Count is <1 or >100||input.Numbers.Any(n=>!EmployeeNumber.IsValid(n)))return new(false,"Revisa responsable y comensales. El grupo admite entre 1 y 100 servicios.");
  if(input.Numbers.Distinct(StringComparer.Ordinal).Count()!=input.Numbers.Count)return new(false,"Hay un número repetido en la lista. Revisa los gafetes.");
  var coordinator=user.IsInRole(AccessProfiles.Coordinator);
  var room=coordinator?await db.DiningRooms.SingleOrDefaultAsync(r=>r.Id==input.RoomId):(await meals.Terminal(ip))?.DiningRoom;
  if(room==null)return new(false,"Selecciona un comedor válido o revisa la terminal.");
  if(coordinator&&!MealTypes.IsKnown(input.ServiceType??""))return new(false,"Selecciona DYN, COM o CEN.");
  var (date,dateError)=meals.ResolveServiceDate(coordinator,input.ServiceDate);
  if(dateError!=null)return new(false,dateError);
  if(input.OwnQuantity is <0 or >2||input.OwnQuantity==2&&!input.Numbers.Contains(input.CollectorNumber)||input.OwnQuantity==0&&input.Numbers.Contains(input.CollectorNumber))return new(false,"Revisa la cantidad propia del responsable (cero, uno o dos servicios).");
  if(input.Numbers.Count+Math.Max(0,input.OwnQuantity-1)>100)return new(false,"El grupo admite como máximo 100 servicios, incluyendo los propios del responsable.");
  var actor=user.Identity?.Name??"";
  var legacyFingerprint=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{input.CollectorNumber,Numbers=input.Numbers.OrderBy(n=>n,StringComparer.Ordinal).ToArray(),Room=room.Id,Type=coordinator?input.ServiceType:null}))));
  var fingerprint=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{input.CollectorNumber,Numbers=input.Numbers.OrderBy(n=>n,StringComparer.Ordinal).ToArray(),Room=room.Id,Type=coordinator?input.ServiceType:null,input.OwnQuantity,input.ServiceDate}))));
  await using var tx=await db.Database.BeginTransactionAsync();
  var requestLock=System.Buffers.Binary.BinaryPrimitives.ReadInt64LittleEndian(SHA256.HashData(input.RequestId.ToByteArray()))|long.MinValue;
  await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({requestLock})");
  var saved=await db.PickupBatches.AsNoTracking().SingleOrDefaultAsync(b=>b.Id==input.RequestId);
  if(saved!=null){
   if(saved.Operator!=actor||saved.Ip!=ip||(saved.Fingerprint!=fingerprint&&!(input.OwnQuantity==1&&input.ServiceDate==null&&saved.Fingerprint==legacyFingerprint)))return new(false,"Este identificador ya se utilizó para otra entrega.");
   var active=await db.Consumptions.CountAsync(c=>c.PickupBatchId==saved.Id);
   return new(true,$"Entrega procesada previamente: {active} servicios vigentes, {saved.Count-active} eliminados. No se duplicaron.");
  }
  var allNumbers=input.Numbers.Append(input.CollectorNumber).Distinct().ToList();
  var people=await db.Employees.Where(e=>allNumbers.Contains(e.Number)).ToListAsync();
  // Mismos bloqueos que el registro individual, ordenados para evitar interbloqueos.
  foreach(var person in people.OrderBy(e=>e.Id))await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock({(long)person.Id})");
  foreach(var person in people)await db.Entry(person).ReloadAsync();
  foreach(var number in allNumbers)if(!people.Any(e=>e.Number==number&&e.Active==true))return new(false,$"El empleado {number} no existe o está de baja. No se guardó ningún servicio.");
  var collector=people.Single(e=>e.Number==input.CollectorNumber);
  var now=meals.Now;var local=MealService.Local(now);var type=input.ServiceType;
  if(!coordinator){var period=await meals.PeriodAtAsync(room.Id,now);if(period.Window==null)return new(false,period.Error!);type=period.Window.Type;}
  if(input.OwnQuantity==2&&type!="CEN")return new(false,"Sólo en cena se pueden incluir dos servicios propios del responsable.");
  var selected=people.Where(e=>input.Numbers.Contains(e.Number)).ToList();var ids=selected.Select(e=>e.Id).ToList();
  var counts=await db.Consumptions.Where(c=>ids.Contains(c.EmployeeId)&&c.ServiceDate==date&&c.Type==type).GroupBy(c=>c.EmployeeId).Select(g=>new{Id=g.Key,Count=g.Count()}).ToDictionaryAsync(x=>x.Id,x=>x.Count);
  var totals=await db.Consumptions.Where(c=>ids.Contains(c.EmployeeId)&&c.ServiceDate==date).GroupBy(c=>c.EmployeeId).Select(g=>new{Id=g.Key,Count=g.Count()}).ToDictionaryAsync(x=>x.Id,x=>x.Count);
  int Quantity(Employee e)=>e.Number==input.CollectorNumber?input.OwnQuantity:1;
  foreach(var person in selected){var error=MealLimits.Error(type!,counts.GetValueOrDefault(person.Id),totals.GetValueOrDefault(person.Id),Quantity(person));if(error!=null)return new(false,$"Empleado {person.Number}: {error} No se guardó ningún servicio del grupo.",LimitReached:true);}
  var warnings=selected.Where(e=>counts.GetValueOrDefault(e.Id)>0).Select(e=>new PickupWarning(e.Number,e.Name,counts[e.Id])).ToList();
  if(warnings.Any(w=>input.ConfirmedType!=type||input.ConfirmedCounts==null||!input.ConfirmedCounts.TryGetValue(w.Number,out var accepted)||accepted!=w.Count))return new(false,"Hay servicios previos en este segmento. Revisa antes de continuar.",true,type,warnings);
  var sequences=await db.Consumptions.IgnoreQueryFilters().Where(c=>ids.Contains(c.EmployeeId)&&c.ServiceDate==date).GroupBy(c=>c.EmployeeId).Select(g=>new{Id=g.Key,Last=g.Max(c=>c.DailySequence)}).ToDictionaryAsync(x=>x.Id,x=>x.Last);
  db.PickupBatches.Add(new(){Id=input.RequestId,CollectorNumber=collector.Number,CollectorName=collector.Name,DiningRoomId=room.Id,Type=type!,OccurredAt=now,Operator=actor,Ip=ip,Fingerprint=fingerprint,Count=selected.Sum(Quantity)});
  foreach(var person in selected)for(var unit=1;unit<=Quantity(person);unit++)db.Consumptions.Add(new(){RequestId=Guid.NewGuid(),EmployeeId=person.Id,DiningRoomId=room.Id,OccurredAt=now,ServiceDate=date,Type=type!,SpecialShift=person.SpecialShift,EmployeeName=person.Name,Position=person.Position,Ip=ip,Operator=actor,DailySequence=sequences.GetValueOrDefault(person.Id)+unit,PickupBatchId=input.RequestId,CollectedByNumber=collector.Number,CollectedByName=collector.Name});
  await db.SaveChangesAsync();await tx.CommitAsync();
  return new(true,$"Servicio aplicado: {selected.Sum(Quantity)} servicios de {MealTypes.Name(type!)} · {date:dd/MM/yyyy} · Capturado {local:dd/MM/yyyy HH:mm:ss}. Responsable: {collector.Number} · {collector.Name}.");
 }
}
