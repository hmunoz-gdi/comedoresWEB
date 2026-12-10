using Comedores.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Comedores")
    ?? throw new InvalidOperationException("Configure ConnectionStrings__Comedores.");
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<AppDb>(o=>o.UseNpgsql(connection));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o=> {
 o.Password.RequiredLength=12; o.Lockout.MaxFailedAccessAttempts=3; o.Lockout.AllowedForNewUsers=true;
}).AddEntityFrameworkStores<AppDb>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=> { o.LoginPath="/Login"; o.Cookie.HttpOnly=true; });
builder.Services.AddAuthorization(o=> {
 o.AddPolicy("Services",p=>p.RequireRole(AccessProfiles.Operator,AccessProfiles.Coordinator));
 o.AddPolicy("Reports",p=>p.RequireRole(AccessProfiles.Operator,AccessProfiles.Coordinator,AccessProfiles.Admin,AccessProfiles.HumanResources));
 o.AddPolicy("Catalog",p=>p.RequireRole(AccessProfiles.Catalog));
 o.AddPolicy("FeedbackCapture",p=>p.RequireRole(AccessProfiles.Operator,AccessProfiles.Coordinator,AccessProfiles.Admin));
 o.AddPolicy("FeedbackManagement",p=>p.RequireRole(AccessProfiles.Coordinator,AccessProfiles.Admin));
 o.AddPolicy("Audit",p=>p.RequireRole(AccessProfiles.Admin));
 o.AddPolicy("Users",p=>p.RequireRole(AccessProfiles.Admin));
});
builder.Services.ConfigureApplicationCookie(o=>o.AccessDeniedPath="/Denied");
builder.Services.AddRazorPages(o=> { o.Conventions.AuthorizeFolder("/"); o.Conventions.AuthorizePage("/Register","Services"); o.Conventions.AuthorizePage("/Pickup","Services"); o.Conventions.AuthorizePage("/Reports","Reports"); o.Conventions.AuthorizePage("/Employees","Catalog"); o.Conventions.AuthorizePage("/Users","Users"); o.Conventions.AuthorizePage("/Audit","Audit"); o.Conventions.AuthorizePage("/Feedback","FeedbackCapture"); o.Conventions.AuthorizePage("/FeedbackBoard","FeedbackManagement"); o.Conventions.AuthorizePage("/FeedbackDetail","FeedbackManagement"); o.Conventions.AllowAnonymousToPage("/Login"); o.Conventions.AllowAnonymousToPage("/Error"); });
builder.Services.Configure<SecurityStampValidatorOptions>(o=>o.ValidationInterval=TimeSpan.Zero);
builder.Services.AddScoped<MealService>();
builder.Services.AddScoped<PickupService>();
builder.Services.AddScoped<FeedbackService>();
builder.Services.AddScoped<ConsumptionManagementService>();
builder.Services.AddScoped<EmployeePhotos>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); app.UseHttpsRedirection(); }
if (app.Environment.IsDevelopment() && !app.Configuration.GetValue<bool>("Database:SkipInitialization")) {
 using var scope=app.Services.CreateScope();
 var db=scope.ServiceProvider.GetRequiredService<AppDb>();
 await db.Database.EnsureCreatedAsync();
 if (!await db.DiningRooms.AnyAsync()) {
  db.DiningRooms.AddRange(new DiningRoom {Id=1,Name="SUBESTACION"},new DiningRoom {Id=2,Name="PLATAFORMA"},new DiningRoom {Id=3,Name="CREI"});
  foreach(var id in new[]{1,2,3}) {
   db.MealWindows.AddRange(new MealWindow {DiningRoomId=id,Type="DYN",Start=new(8,0),End=new(11,0)},new MealWindow {DiningRoomId=id,Type="COM",Start=new(14,0),End=new(18,0)},new MealWindow {DiningRoomId=id,Type="CEN",Start=id==3?new(19,0):new(20,30),End=new(22,0)});
  }
  db.Terminals.AddRange(new Terminal{Ip="172.16.66.230",DiningRoomId=1},new Terminal{Ip="172.16.60.54",DiningRoomId=2},new Terminal{Ip="172.16.70.68",DiningRoomId=3});
  db.Employees.AddRange(new Employee{Number="40001",Name="Empleado de demostración",Area="Área de prueba",Position="Operativo",WorkSchedule="Pendiente de RH",Active=true},new Employee{Number="49001",Name="Empleado de turno especial (demo)",Area="Área de prueba",Position="Mando",WorkSchedule="Pendiente de RH",Active=true,SpecialShift=true});
  await db.SaveChangesAsync();
 }
 await LocalProfile.ImportAsync(db,app.Environment);
 var password=app.Configuration["Demo:Password"];
 if(!string.IsNullOrEmpty(password)) {
  var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
  var currentAdministrator=await users.FindByNameAsync(AccessProfiles.AdministrationUserName);
  var legacyAdministrator=await users.FindByNameAsync(AccessProfiles.LegacyAdministrationUserName);
  if(currentAdministrator!=null&&legacyAdministrator!=null)throw new InvalidOperationException("Existen sagdi y demo. Revisa las cuentas antes de continuar; no se fusionan ni reemplazan.");
  if(currentAdministrator==null&&legacyAdministrator==null) {
   var result=await users.CreateAsync(new IdentityUser {UserName=AccessProfiles.AdministrationUserName},password);
   if(!result.Succeeded) throw new InvalidOperationException("La contraseña inicial de sagdi no cumple la política.");
  }
 }
}
// Las tablas de Identity existentes ya admiten roles; no se altera el catálogo.
if(app.Environment.IsDevelopment() && !app.Configuration.GetValue<bool>("Database:SkipInitialization")) {
 using var scope=app.Services.CreateScope();
 var securityDb=scope.ServiceProvider.GetRequiredService<AppDb>();
 // Actualización aditiva para instalaciones existentes: conserva todas las tablas y datos.
 await securityDb.Database.ExecuteSqlRawAsync("""
 CREATE TABLE IF NOT EXISTS "AccountSecurityEvents" (
 "Id" bigint GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
 "OccurredAt" timestamp with time zone NOT NULL,
 "Account" text NOT NULL, "Actor" text NOT NULL, "Action" text NOT NULL, "Reason" text NOT NULL);
 """);
 await securityDb.Database.ExecuteSqlRawAsync("""
 CREATE TABLE IF NOT EXISTS "PickupBatches" (
 "Id" uuid PRIMARY KEY,"CollectorNumber" text NOT NULL,"CollectorName" text NOT NULL,
 "DiningRoomId" integer NOT NULL,"Type" text NOT NULL,"OccurredAt" timestamp with time zone NOT NULL,
 "Operator" text NOT NULL,"Ip" text NOT NULL,"Fingerprint" text NOT NULL,"Count" integer NOT NULL);
 ALTER TABLE "Consumptions" ADD COLUMN IF NOT EXISTS "PickupBatchId" uuid NULL;
 ALTER TABLE "Consumptions" ADD COLUMN IF NOT EXISTS "CollectedByNumber" text NULL;
 ALTER TABLE "Consumptions" ADD COLUMN IF NOT EXISTS "CollectedByName" text NULL;
 DO $$ BEGIN
 IF NOT EXISTS(SELECT 1 FROM pg_constraint WHERE conname='FK_Consumptions_PickupBatches_PickupBatchId' AND conrelid='"Consumptions"'::regclass) THEN
 ALTER TABLE "Consumptions" ADD CONSTRAINT "FK_Consumptions_PickupBatches_PickupBatchId" FOREIGN KEY ("PickupBatchId") REFERENCES "PickupBatches"("Id") ON DELETE RESTRICT;
 END IF; END $$;
 CREATE INDEX IF NOT EXISTS "IX_Consumptions_PickupBatchId" ON "Consumptions"("PickupBatchId");
 """);
 await ConsumptionManagementService.EnsureSchemaAsync(securityDb);
 await AuditLog.EnsureSchemaAsync(securityDb);
 await FeedbackService.EnsureSchemaAsync(securityDb);
 var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
 var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
 foreach(var role in AccessProfiles.All)if(!await roles.RoleExistsAsync(role)) {
  var created=await roles.CreateAsync(new IdentityRole(role));if(!created.Succeeded&&!await roles.RoleExistsAsync(role))throw new InvalidOperationException("No fue posible inicializar perfiles.");
 }
 // Primer acceso de administración en desarrollo. No se cambian perfiles ya asignados.
 if(app.Environment.IsDevelopment()) {
  var currentAdministrator=await users.FindByNameAsync(AccessProfiles.AdministrationUserName);
  var legacyAdministrator=await users.FindByNameAsync(AccessProfiles.LegacyAdministrationUserName);
  if(currentAdministrator!=null&&legacyAdministrator!=null)throw new InvalidOperationException("Existen sagdi y demo. Revisa las cuentas antes de continuar; no se fusionan ni reemplazan.");
  var demo=currentAdministrator??legacyAdministrator;
  if(demo!=null&&(await users.GetRolesAsync(demo)).Count==0) {
   var assigned=await users.AddToRolesAsync(demo,AccessProfiles.All);
   if(!assigned.Succeeded)throw new InvalidOperationException("No fue posible asignar los perfiles iniciales.");
   await users.UpdateSecurityStampAsync(demo);
  }
 }
}
app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication();
app.Use(async(context,next)=>{
 if(context.User.Identity?.IsAuthenticated==true && !context.Request.Path.StartsWithSegments("/Login") && !context.Request.Path.StartsWithSegments("/Denied") && !context.Request.Path.StartsWithSegments("/Error")) {
  var meals=context.RequestServices.GetRequiredService<MealService>();
  var denied=await meals.OperatorAccessErrorAsync(context.User,meals.ResolveIp(context.Connection.RemoteIpAddress));
  if(denied!=null){
   var auditDb=context.RequestServices.GetRequiredService<AppDb>();
   auditDb.AuditLogs.Add(AuditLog.Request(context,"Acceso rechazado por terminal","Equipo",denied));await auditDb.SaveChangesAsync();
   await context.RequestServices.GetRequiredService<SignInManager<IdentityUser>>().SignOutAsync();
   var temp=context.RequestServices.GetRequiredService<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataDictionaryFactory>().GetTempData(context);
   temp["TerminalAccessError"]=denied;temp.Save();
   context.Response.Redirect(context.Request.PathBase+"/Login");return;
  }
 }
 await next();
});
app.Use(async(context,next)=>{
 var actor=context.User.Identity?.Name;
 await next();
 // Sólo consultas de módulos y exportaciones, sin cuerpos, contraseñas ni parámetros completos.
 var handler=context.Request.Query["handler"].ToString().ToLowerInvariant();var path=context.Request.Path.Value??"";
 var denied=context.Response.StatusCode==403||(context.Response.StatusCode==302&&context.Response.Headers.Location.ToString().Contains("/Denied",StringComparison.OrdinalIgnoreCase));
 if(actor!=null&&(context.Response.StatusCode==200||denied)&&context.Request.Method=="GET"&&
    (new[]{"/Reports","/Audit","/Users","/Employees","/Pickup","/Register","/FeedbackBoard","/FeedbackDetail"}.Contains(path,StringComparer.OrdinalIgnoreCase))&&
    (handler is "" or "csv" or "excel" or "lookup")){
  var db=context.RequestServices.GetRequiredService<AppDb>();
  var target=path;
  var number=context.Request.Query["number"].ToString();if(EmployeeNumber.IsValid(number))target+=" · Empleado "+number;
  db.AuditLogs.Add(AuditLog.Request(context,denied?"Acceso no autorizado":(handler=="csv"||handler=="excel")?"Exportación de reporte":handler=="lookup"?"Consulta de empleado":"Consulta de módulo",target));
  await db.SaveChangesAsync();
 }
});
app.UseAuthorization(); app.MapRazorPages();
app.Run();
