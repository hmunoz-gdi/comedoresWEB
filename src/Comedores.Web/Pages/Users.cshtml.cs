using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace Comedores.Web.Pages;
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public class UsersModel(UserManager<IdentityUser> users,RoleManager<IdentityRole> roles,AppDb db,ILogger<UsersModel> logger):PageModel {
 [BindProperty(SupportsGet=true)] public string? SelectedUser{get;set;}
 public bool CanResetPasswords=>User.IsInRole(AccessProfiles.Admin)&&string.Equals(User.Identity?.Name,AccessProfiles.AdministrationUserName,StringComparison.OrdinalIgnoreCase);
 public bool ExistingSelected{get;set;}
 public bool SelectedAdministrator{get;set;}
 public bool SelectedLocked{get;set;}
 [BindProperty,Required,StringLength(100)] public string Username{get;set;}="";
 [BindProperty] public string? Password{get;set;}
 [BindProperty,Required] public string Profile{get;set;}=AccessProfiles.Operator;
 [TempData] public string? Message{get;set;}
 [BindProperty] public int? RoomId{get;set;}
 public List<AccountSecurityEvent> SecurityEvents{get;set;}=[];
 public List<DiningRoom> Rooms{get;set;}=[];
 public List<(string Name,string Roles,string Room,bool Locked)> Accounts{get;set;}=[];
 public async Task OnGetAsync(){
  SecurityEvents=await db.AccountSecurityEvents.AsNoTracking().OrderByDescending(e=>e.Id).Take(50).ToListAsync();
  Rooms=await db.DiningRooms.OrderBy(r=>r.Name).ToListAsync();
  foreach(var account in await users.Users.OrderBy(u=>u.UserName).ToListAsync()) {
   var claim=(await users.GetClaimsAsync(account)).FirstOrDefault(c=>c.Type==AccessProfiles.RoomClaim)?.Value;
   var room=int.TryParse(claim,out var id)?Rooms.FirstOrDefault(r=>r.Id==id)?.Name:null;
   Accounts.Add((account.UserName??"",string.Join(", ",await users.GetRolesAsync(account)),room??"—",await users.IsLockedOutAsync(account)));
   if(!string.IsNullOrWhiteSpace(SelectedUser)&&string.Equals(users.NormalizeName(SelectedUser),account.NormalizedUserName,StringComparison.Ordinal)) {
    var roles=await users.GetRolesAsync(account);
    Username=account.UserName??"";ExistingSelected=true;SelectedAdministrator=roles.Contains(AccessProfiles.Admin);SelectedLocked=await users.IsLockedOutAsync(account);
    Profile=SelectedAdministrator?"":roles.FirstOrDefault(r=>r==AccessProfiles.Coordinator||r==AccessProfiles.Catalog||r==AccessProfiles.Operator||r==AccessProfiles.HumanResources)??"";
    RoomId=int.TryParse(claim,out var roomId)?roomId:null;
   }
  }
  if(!string.IsNullOrWhiteSpace(SelectedUser)&&!ExistingSelected)Message="No se encontró la cuenta seleccionada.";
 }
 public async Task<IActionResult> OnPostResetPasswordAsync(string? accountName,string? newPassword,string? confirmPassword,string? adminPassword,string? resetReason) {
  if(!CanResetPasswords)return Forbid();
  IActionResult Back(string message){Message=message;return RedirectToPage(new{SelectedUser=accountName});}
  if(string.IsNullOrWhiteSpace(accountName)||accountName.Length>100||string.IsNullOrWhiteSpace(resetReason)||resetReason.Trim().Length<5||resetReason.Length>300)
   return Back("Selecciona una cuenta e indica el motivo del cambio (entre 5 y 300 caracteres).");
  if(string.IsNullOrEmpty(newPassword)||newPassword.Length>256||newPassword!=confirmPassword)
   return Back("Las contraseñas nuevas deben coincidir y tener como máximo 256 caracteres.");
  var administrator=await users.FindByNameAsync(User.Identity!.Name!);
  if(administrator==null||string.IsNullOrEmpty(adminPassword)||!await users.CheckPasswordAsync(administrator,adminPassword))
   return Back("No se confirmó tu contraseña administrativa. No se realizó ningún cambio.");
  await using var tx=await db.Database.BeginTransactionAsync();
  var normalized=users.NormalizeName(accountName.Trim());
  await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtext({normalized}))");
  var account=await users.FindByNameAsync(accountName.Trim());
  if(account==null)return Back("No se encontró la cuenta seleccionada.");
  var token=await users.GeneratePasswordResetTokenAsync(account);
  var result=await users.ResetPasswordAsync(account,token,newPassword);
  if(!result.Succeeded)return Back("No se cambió la contraseña. Usa al menos 12 caracteres con mayúsculas, minúsculas, números y símbolos.");
  db.AccountSecurityEvents.Add(new(){OccurredAt=DateTime.UtcNow,Account=account.UserName??"",Actor=User.Identity.Name!,Action="Cambio de contraseña",Reason=resetReason.Trim()});
  await db.SaveChangesAsync();await tx.CommitAsync();
  logger.LogInformation("Cambio administrativo de contraseña. AdministradorId={AdministratorId} CuentaId={AccountId}",administrator.Id,account.Id);
  return Back("Contraseña cambiada. Las sesiones anteriores dejarán de ser válidas. El bloqueo, perfil y comedor se conservan; desbloquea la cuenta por separado si corresponde.");
 }
 public async Task<IActionResult> OnPostUnlockAsync(string accountName,string reason) {
  if(string.IsNullOrWhiteSpace(accountName)||accountName.Length>100||string.IsNullOrWhiteSpace(reason)||reason.Trim().Length<5||reason.Length>300){Message="Escribe el motivo del desbloqueo (entre 5 y 300 caracteres), después de verificar la identidad del solicitante.";return RedirectToPage();}
  await using var tx=await db.Database.BeginTransactionAsync();
  var normalized=users.NormalizeName(accountName.Trim());
  await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtext({normalized}))");
  var account=await users.FindByNameAsync(accountName.Trim());
  if(account==null){Message="No se encontró la cuenta.";return RedirectToPage();}
  if(!await users.IsLockedOutAsync(account)){Message="La cuenta ya está habilitada.";return RedirectToPage();}
  var reset=await users.ResetAccessFailedCountAsync(account);
  var unlock=await users.SetLockoutEndDateAsync(account,null);
  var stamp=await users.UpdateSecurityStampAsync(account);
  if(!reset.Succeeded||!unlock.Succeeded||!stamp.Succeeded){Message="No fue posible desbloquear la cuenta. Reintenta o consulta a Sistemas.";return RedirectToPage();}
  db.AccountSecurityEvents.Add(new(){OccurredAt=DateTime.UtcNow,Account=account.UserName??"",Actor=User.Identity?.Name??"",Action="Desbloqueo",Reason=reason.Trim()});await db.SaveChangesAsync();
  await tx.CommitAsync();
  logger.LogInformation("Desbloqueo administrativo. Administrador={Administrator} CuentaId={AccountId} Motivo={Reason}",User.Identity?.Name,account.Id,reason.Trim().Replace('\r',' ').Replace('\n',' '));
  Message="Cuenta desbloqueada. El usuario puede iniciar sesión con su contraseña habitual.";return RedirectToPage();
 }
 public async Task<IActionResult> OnPostAsync(string operation){
  if(!ModelState.IsValid||!new[]{AccessProfiles.Operator,AccessProfiles.Catalog,AccessProfiles.Coordinator,AccessProfiles.HumanResources}.Contains(Profile)){Message="Indica usuario y un perfil válido.";return RedirectToPage();}
  if(Profile==AccessProfiles.Operator&&(RoomId==null||!await db.DiningRooms.AnyAsync(r=>r.Id==RoomId))){Message="Selecciona el comedor del operador.";return RedirectToPage();}
  await using var tx=await db.Database.BeginTransactionAsync();
  if(Profile!=AccessProfiles.Operator)RoomId=null;
  var normalized=users.NormalizeName(Username.Trim());
  await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtext({normalized}))");
  var account=await users.FindByNameAsync(Username.Trim());
  if(operation=="create"){
   if(account!=null){Message="El usuario ya existe. Usa Cambiar perfil.";return RedirectToPage();}
   if(string.IsNullOrEmpty(Password)){Message="Introduce una contraseña de al menos 12 caracteres, con mayúsculas, minúsculas, números y símbolos.";return RedirectToPage();}
   account=new IdentityUser{UserName=Username.Trim()};var created=await users.CreateAsync(account,Password);
   if(!created.Succeeded){Message="No se creó la cuenta. Revisa el nombre de usuario y usa una contraseña de al menos 12 caracteres con mayúsculas, minúsculas, números y símbolos.";return RedirectToPage();}
  }else if(operation=="profile"){
   if(account==null){Message="El usuario no existe.";return RedirectToPage();}
   if(await users.IsInRoleAsync(account,AccessProfiles.Admin)){Message="La cuenta administradora se conserva para gestionar el sistema. Usa cuentas operativas separadas.";return RedirectToPage();}
  }else return BadRequest();
  // Alta del nuevo rol sólo cuando Administración lo asigna; no se inicializa producción.
  if(Profile==AccessProfiles.HumanResources) {
   await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(hashtext({"sicom:role:"+AccessProfiles.HumanResources}))");
   if(!await roles.RoleExistsAsync(Profile)) {
    var createdRole=await roles.CreateAsync(new IdentityRole(Profile));
    if(!createdRole.Succeeded){Message="No fue posible crear el perfil Recursos Humanos. No se guardaron cambios.";return RedirectToPage();}
   }
  }
  // Se asigna un solo perfil y se retiran las asignaciones anteriores.
  var previous=await users.GetRolesAsync(account!);
  var removed=await users.RemoveFromRolesAsync(account!,previous);
  var added=removed.Succeeded?await users.AddToRoleAsync(account!,Profile):removed;
  var claims=await users.GetClaimsAsync(account!);
  var claimsRemoved=await users.RemoveClaimsAsync(account!,claims.Where(c=>c.Type==AccessProfiles.RoomClaim));
  var claimAdded=Profile==AccessProfiles.Operator?await users.AddClaimAsync(account!,new System.Security.Claims.Claim(AccessProfiles.RoomClaim,RoomId!.Value.ToString())):IdentityResult.Success;
  var stamp=await users.UpdateSecurityStampAsync(account!);
  if(added.Succeeded&&stamp.Succeeded&&claimsRemoved.Succeeded&&claimAdded.Succeeded){
   db.AccountSecurityEvents.Add(new(){OccurredAt=DateTime.UtcNow,Actor=User.Identity?.Name??"",Account=account!.UserName??"",Action=operation=="create"?"Alta de usuario":"Cambio de perfil y comedor",Reason=$"Perfiles anteriores: {string.Join(", ",previous)} · Perfil actual: {Profile} · Comedor anterior: {claims.FirstOrDefault(c=>c.Type==AccessProfiles.RoomClaim)?.Value??"sin asignación"} · Comedor actual: {RoomId?.ToString()??"sin asignación"}"});
   await db.SaveChangesAsync();await tx.CommitAsync();
  }
  Message=added.Succeeded&&stamp.Succeeded&&claimsRemoved.Succeeded&&claimAdded.Succeeded?"Perfil guardado. El usuario debe iniciar sesión nuevamente.":"No se pudo completar la asignación. Revisa el perfil de esta cuenta antes de utilizarla.";
  if(operation=="profile")return RedirectToPage(new{SelectedUser=Username.Trim()});
  return RedirectToPage();
 }
}
