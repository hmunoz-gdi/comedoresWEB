using Comedores.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using System.IO.Compression;
using System.Xml.Linq;

static class ServiceRulesChecks {
 public static async Task Run(Action<bool,string> check){
  var name="comedores_rules_"+Guid.NewGuid().ToString("N");var options=new DbContextOptionsBuilder<AppDb>().UseNpgsql($"Host=127.0.0.1;Username=comedores;Database={name}").Options;
  ClaimsPrincipal Person(string role)=>new(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,"usuario-prueba"),new Claim(ClaimTypes.Role,role),new Claim(AccessProfiles.RoomClaim,"1")},"test"));
  var coord=Person(AccessProfiles.Coordinator);var op=Person(AccessProfiles.Operator);var cat=Person(AccessProfiles.Catalog);
  var context=new DefaultHttpContext{User=coord};var config=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{{"Demo:Now","2026-12-08T20:30:00Z"}}).Build();
  AppDb Open()=>new(options,new HttpContextAccessor{HttpContext=context});
  MealService Meals(AppDb db)=>new(db,config,new DevEnvironment());
  await using var setup=new AppDb(options);
  try{
   await setup.Database.EnsureCreatedAsync();
   setup.DiningRooms.AddRange(new DiningRoom{Id=1,Name="SUBESTACION"},new DiningRoom{Id=2,Name="PLATAFORMA"});setup.Terminals.Add(new Terminal{Ip="10.0.0.1",DiningRoomId=1});
   setup.MealWindows.Add(new MealWindow{DiningRoomId=1,Type="COM",Start=new(14,0),End=new(18,0)});
   setup.Employees.AddRange(Enumerable.Range(1,5).Select(i=>new Employee{Id=i,Number=$"4000{i}",Name=$"Persona ficticia {i}",Active=true}));await setup.SaveChangesAsync();
   var past=new DateOnly(2026,12,7);var day=new DateOnly(2026,12,8);
   async Task<MealRegistrationResult> Add(string type,string number="40001",int room=1,DateOnly? date=null,int? count=null,string? confirmed=null,Guid? request=null,ClaimsPrincipal? user=null){await using var db=Open();return await Meals(db).RegisterForUser(user??coord,number,"10.0.0.1",request??Guid.NewGuid(),count,confirmed,type,room,date??past);}
   check((await Add("DYN")).Ok,"Retroactivo: primer desayuno permitido");
   check(!(await Add("DYN",room:2,count:1,confirmed:"DYN")).Ok,"Máximo un desayuno entre comedores aun con confirmación");
   check((await Add("COM")).Ok&&!(await Add("COM",count:1,confirmed:"COM")).Ok,"Máximo una comida por fecha");
   check((await Add("CEN")).Ok,"Primera cena permitida además de desayuno y comida");
   var second=Guid.NewGuid();var warning=await Add("CEN",room:2,request:second);check(warning.NeedsConfirmation&&warning.SegmentCount==1,"Segunda cena advierte una cena previa en otro comedor");
   check((await Add("CEN",room:2,count:1,confirmed:"CEN",request:second)).Ok,"Segunda cena confirmada permitida");
   var exceeded=await Add("CEN",count:2,confirmed:"CEN");
   check(!exceeded.Ok,"Tercera cena bloqueada aun con confirmación");
   check(exceeded.LimitReached&&!exceeded.NeedsConfirmation,"Máximo individual produce aviso sin posibilidad de continuar");
   check((await Add("CEN",room:2,request:second)).Ok,"Reenvío de segunda cena no duplica aun con cupo agotado");
   check(!(await Add("CEN",room:2,date:day,request:second)).Ok,"No reutilizar solicitud guardada para otra fecha");
   await using(var db=Open()){
    var rows=await db.Consumptions.Where(c=>c.EmployeeId==1).ToListAsync();check(rows.Count==4&&rows.All(c=>c.ServiceDate==past&&c.OccurredAt==DateTime.Parse("2026-12-08T20:30:00Z").ToUniversalTime()),"Cuatro servicios conservan fecha histórica y momento de captura separados");
    check(await db.AuditLogs.CountAsync(a=>a.Action=="Registro de servicio"&&a.Detail.Contains("07/12/2026"))==4,"Auditoría real identifica fecha de servicio retroactivo");
   }
   check(!(await Add("COM",date:day.AddDays(1))).Ok,"Coordinación no puede capturar en fecha futura");
   check(!(await Add("COM",user:op)).Ok,"Operación no puede falsificar fecha retroactiva");
   check(!(await Add("COM",user:cat)).Ok,"Catálogo no puede registrar retroactivos");
   await using(var db=Open()){
    var m=Meals(db);check((await ServiceCounter.ReadAsync(db,m,coord,"",1,"CEN",past)).Count==1&&(await ServiceCounter.ReadAsync(db,m,coord,"",2,"CEN",past)).Count==1,"Contador de Coordinación usa fecha, tipo y comedor elegidos");
    check((await ServiceCounter.ReadAsync(db,m,op,"10.0.0.1",1,"COM",past)).Count==null,"Contador del operador rechaza fecha forjada");
   }
   var own=new PickupInput(Guid.NewGuid(),"40002",["40002","40003","40004"],"CEN",1,OwnQuantity:2,ServiceDate:past);
   async Task<PickupResult> Group(PickupInput input){await using var db=Open();return await new PickupService(db,Meals(db)).RegisterAsync(coord,"10.0.0.1",input);}
   check(!(await Group(own with{OwnQuantity=3})).Ok,"Entrega rechaza cantidad propia mayor a dos");
   check(!(await Group(own with{ServiceDate=day.AddDays(1)})).Ok,"Entrega rechaza fecha futura");
   check(!(await Group(own with{Numbers=["40003"]})).Ok,"Dos propias requieren incluir al responsable en la lista");
   var large=Enumerable.Range(42000,99).Select(n=>n.ToString()).Append("40002").ToList();
   check(!(await Group(own with{Numbers=large})).Ok,"Límite del grupo incluye ambas cenas propias dentro de los cien servicios");
   check((await Group(own)).Ok,"Entrega: dos cenas propias más una por compañero");
   await using(var db=Open()){
    var rows=await db.Consumptions.Include(c=>c.Employee).Where(c=>c.PickupBatchId==own.RequestId).ToListAsync();
    check(rows.Count==4&&rows.Count(c=>c.EmployeeId==2)==2&&rows.Count(c=>c.IsTakeaway)==2,"Dos propias no se clasifican como encargos; cada compañero tiene una");
    check((await db.PickupBatches.SingleAsync(b=>b.Id==own.RequestId)).Count==4&&rows.Where(c=>c.EmployeeId==2).Select(c=>c.DailySequence).Order().SequenceEqual(new[]{1,2}),"Folio cuenta servicios y conserva consecutivos distintos para dos propias");
   }
   check((await Group(own)).Ok&&!(await Group(own with{OwnQuantity=1})).Ok&&!(await Group(own with{ServiceDate=day})).Ok,"Entrega idempotente: cantidad y fecha forman parte de la identidad del envío");
   check(!(await Group(own with{RequestId=Guid.NewGuid(),ServiceType="COM"})).Ok,"No permitir dos propias fuera de cena");
   check(!(await Group(own with{RequestId=Guid.NewGuid(),Numbers=["40003","40003"],OwnQuantity=0})).Ok,"No duplicar un compañero dentro de la misma entrega");
   var next=new PickupInput(Guid.NewGuid(),"40002",["40003"],"CEN",1,OwnQuantity:0,ServiceDate:past);
   var nextWarning=await Group(next);check(nextWarning.NeedsConfirmation,"Compañero puede recibir su segunda cena en otra entrega con aviso");
   check((await Group(next with{ConfirmedType="CEN",ConfirmedCounts=new(){{"40003",1}}})).Ok,"Segunda entrega de un compañero respeta el límite de dos cenas");
   var invalidGroup=new PickupInput(Guid.NewGuid(),"40002",["40003","40005"],"CEN",1,OwnQuantity:0,ServiceDate:past);
   var exceededGroup=await Group(invalidGroup);
   check(!exceededGroup.Ok,"Grupo se rechaza íntegro si un empleado agotó cenas");
   check(exceededGroup.LimitReached&&!exceededGroup.NeedsConfirmation,"Máximo de grupo produce aviso sin confirmación para excederlo");
   await using(var db=Open())check(!await db.Consumptions.AnyAsync(c=>c.EmployeeId==5),"Rechazo de grupo no guarda parcialmente al compañero válido");
   // Queda una cena: dos solicitudes individuales y una entrega compiten por el mismo cupo.
   var concurrentGroup=new PickupInput(Guid.NewGuid(),"40002",["40004"],"CEN",2,ConfirmedType:"CEN",ConfirmedCounts:new(){{"40004",1}},OwnQuantity:0,ServiceDate:past);
   await Task.WhenAll(Add("CEN","40004",2,count:1,confirmed:"CEN"),Add("CEN","40004",1,count:1,confirmed:"CEN"),Group(concurrentGroup));
   await using(var db=Open())check(await db.Consumptions.CountAsync(c=>c.EmployeeId==4&&c.Type=="CEN"&&c.ServiceDate==past)==2,"Concurrencia entre grupos e individuales no supera el último cupo");
   await using(var db=Open()){
    var row=await db.Consumptions.FirstAsync(c=>c.EmployeeId==1&&c.Type=="COM");await new ConsumptionManagementService(db).CancelAsync(coord,row.Id,"Servicio capturado por error");
   }
   check((await Add("COM")).Ok,"Cancelación libera cupo sin borrar el historial");
   await using(var db=Open())check(await db.Consumptions.IgnoreQueryFilters().Where(c=>c.EmployeeId==1).MaxAsync(c=>c.DailySequence)==5&&await db.Consumptions.CountAsync(c=>c.EmployeeId==1)==4,"El máximo de cuatro usa servicios vigentes, no el consecutivo histórico");
   var legacy=new PickupInput(Guid.NewGuid(),"40005",["40005"],"DYN",1);
   check((await Group(legacy)).Ok,"Entrega con formato anterior admite una cantidad propia implícita");
   await using(var db=Open()){
    var batch=await db.PickupBatches.SingleAsync(b=>b.Id==legacy.RequestId);
    batch.Fingerprint=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(new{legacy.CollectorNumber,Numbers=legacy.Numbers.OrderBy(n=>n,StringComparer.Ordinal).ToArray(),Room=1,Type=legacy.ServiceType}))));await db.SaveChangesAsync();
   }
   check((await Group(legacy)).Ok,"Se reconocen reenvíos de folios anteriores a la versión 1.1 sin duplicarlos");
   await using(var db=Open()){
    var rows=await db.Consumptions.Include(c=>c.Employee).Include(c=>c.DiningRoom).OrderBy(c=>c.EmployeeId).ToListAsync();
    rows[0].EmployeeName="=SUM(A1:A2)";rows[0].Employee.Number="00123";
    var csv=System.Text.Encoding.UTF8.GetString(ReportCsv.Build(rows,false));check(csv.Contains("sep=;\r\n")&&csv.Contains("\"'=SUM(A1:A2)\""),"CSV declara separador para Excel y conserva protección de fórmulas");
    var bytes=ReportExcel.Build(rows,false);using var stream=new MemoryStream(bytes);using var zip=new ZipArchive(stream,ZipArchiveMode.Read);XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    var xml=XDocument.Load(zip.GetEntry("xl/worksheets/sheet1.xml")!.Open());var cells=xml.Descendants(ns+"c").ToList();
    check(zip.GetEntry("[Content_Types].xml")!=null&&cells.Any(c=>c.Value=="00123")&&cells.Any(c=>c.Value=="=SUM(A1:A2)")&&!xml.Descendants(ns+"f").Any(),"Excel nativo mantiene columnas, ceros iniciales y fórmulas como texto literal");
    check(xml.Descendants(ns+"row").Count()==rows.Count+1,"Excel conserva todas las filas filtradas");
    var summary=ReportCsv.Rows(rows,true);check(summary[0].Contains("Hora primera cena")&&summary[0].Contains("Hora segunda cena")&&summary[0].Contains("Fecha y hora de captura"),"Resumen separa las dos cenas y distingue fecha de captura");
    await File.WriteAllBytesAsync(Path.Combine(Path.GetTempPath(),"sicom-11-detalle.xlsx"),bytes);await File.WriteAllBytesAsync(Path.Combine(Path.GetTempPath(),"sicom-11-resumen.xlsx"),ReportExcel.Build(rows,true));
   }
  }finally{await setup.Database.EnsureDeletedAsync();}
 }
}
