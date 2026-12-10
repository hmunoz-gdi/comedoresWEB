// Prueba aislada: base temporal propia, datos ficticios y arranque Production sin semillas.
const {chromium}=require('playwright'),assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),{execFileSync,spawn}=require('node:child_process'),{randomBytes,randomUUID}=require('node:crypto');
(async()=>{
 const database='sicom_rh_'+randomBytes(6).toString('hex'),base='http://127.0.0.1:5114',password=fs.readFileSync('.local/demo-password','utf8').trim(),web=path.resolve(process.env.TEST_WEB||'src/Comedores.Web');
 const binary=path.resolve(process.env.TEST_BINARY||path.join(web,'bin/Debug/net10.0/Comedores.Web.dll'));
 const docker=['--host=unix:///var/run/docker.sock','exec','-i','comedores-postgres'];
 const run=(exe,args=[],input)=>execFileSync('docker',[...docker,exe,...args],{encoding:'utf8',input,stdio:['pipe','pipe','pipe']});
 const sql=q=>run('psql',['-U','comedores','-d',database,'-At','-v','ON_ERROR_STOP=1','-c',q]).trim();
 let server,browser,log='';
 async function stop(){if(server&&server.exitCode===null){const exited=new Promise(r=>server.once('exit',r));server.kill('SIGTERM');await exited;}}
 async function start(mode){
  server=spawn(process.env.TEST_DOTNET||'dotnet',[binary,'--urls',base],{cwd:web,stdio:['ignore','pipe','pipe'],env:{...process.env,ASPNETCORE_ENVIRONMENT:mode,ConnectionStrings__Comedores:`Host=127.0.0.1;Username=comedores;Database=${database}`,Demo__Password:password,Demo__TerminalIp:'172.16.66.230'}});
  server.stdout.on('data',d=>log+=d);server.stderr.on('data',d=>log+=d);
  for(let i=0;i<150;i++){if(server.exitCode!==null)throw Error('Falló arranque aislado: '+log.slice(-1000));try{if((await fetch(base+'/Login')).status===200)return;}catch{}await new Promise(r=>setTimeout(r,100));}throw Error('Sin respuesta del entorno de prueba');
 }
 run('createdb',['-U','comedores',database]);
 try{
  await start('Development');await stop();
  sql(`DELETE FROM "AspNetUserRoles" WHERE "RoleId" IN (SELECT "Id" FROM "AspNetRoles" WHERE "Name"='RecursosHumanos');DELETE FROM "AspNetRoles" WHERE "Name"='RecursosHumanos';`);
  sql(`INSERT INTO "Consumptions" ("RequestId","EmployeeId","DiningRoomId","OccurredAt","ServiceDate","Type","SpecialShift","EmployeeName","Position","Ip","Operator","DailySequence","IsCancelled") SELECT gen_random_uuid(),e."Id",r."Id",'2026-12-10T15:00:00Z','2026-12-10','DYN',false,e."Name",e."Position",'127.0.0.1','prueba',r."Id",false FROM "Employees" e CROSS JOIN "DiningRooms" r WHERE e."Number"='40001';`);
  const snapshot=()=>sql(`SELECT (SELECT count(*) FROM "Employees"),(SELECT count(*) FROM "AspNetUsers"),(SELECT count(*) FROM "AspNetRoles"),(SELECT count(*) FROM "Consumptions"),(SELECT count(*) FROM "Terminals");`);
  const before=snapshot();log='';await start('Production');assert.equal(snapshot(),before);assert(!/CREATE TABLE|ALTER TABLE|CREATE INDEX/.test(log));assert.equal(sql(`SELECT count(*) FROM "AspNetRoles" WHERE "Name"='RecursosHumanos'`),'0');
  browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox']});
  async function login(name){const page=await browser.newPage({viewport:{width:1440,height:1000}});await page.goto(base+'/Login');await page.locator('#Username').fill(name);await page.locator('#Password').fill(password);await Promise.all([page.waitForURL(base+'/'),page.getByRole('button',{name:'Iniciar sesión'}).click()]);return page;}
  const admin=await login('sagdi');await admin.goto(base+'/Users');assert.equal(await admin.locator('option[value="RecursosHumanos"]').count(),1);
  const token=await admin.locator('input[name="__RequestVerificationToken"]').first().inputValue();
  for(const [Username,Profile,RoomId] of [['rh_pruebas','RecursosHumanos','2'],['coord_pruebas','Coordinador',''],['oper_pruebas','Operador','1']]){
   const response=await admin.request.post(base+'/Users',{form:{__RequestVerificationToken:token,operation:'create',Username,Password:password,Profile,RoomId}});assert.equal(response.status(),200);
  }
  assert.equal(sql(`SELECT count(*) FROM "AspNetRoles" WHERE "Name"='RecursosHumanos'`),'1');assert.equal(sql(`SELECT count(*) FROM "AspNetUserClaims" c JOIN "AspNetUsers" u ON u."Id"=c."UserId" WHERE u."UserName"='rh_pruebas' AND c."ClaimType"='ComedorId'`),'0');
  const rh=await login('rh_pruebas');assert.equal(await rh.locator('nav a').count(),2);assert.equal(await rh.locator('nav a[href="/Reports"]').count(),1);assert.equal(await rh.locator('.card').count(),1);
  const report='/Reports?From=2026-12-10&To=2026-12-10';await rh.goto(base+report);assert.equal(await rh.locator('#RoomId option').count(),4);assert.equal(await rh.locator('.report-actions a,.report-actions button').count(),2);assert.equal(await rh.locator('.delete-consumption,#delete-consumption-dialog').count(),0);
  const table=await rh.locator('.report-room-summary').innerText();for(const room of ['CREI','PLATAFORMA','SUBESTACION'])assert(table.includes(room));
  for(const room of [1,2,3]){const response=await rh.request.get(base+report+'&RoomId='+room);assert.equal(response.status(),200);assert((await response.text()).includes('TOTAL GENERAL'));}
  const excel=await rh.request.get(base+report+'&handler=Excel&format=resumen');assert.equal(excel.status(),200);assert(excel.headers()['content-type'].includes('spreadsheetml'));assert.equal((await excel.body()).subarray(0,2).toString(),'PK');fs.writeFileSync('/tmp/sicom-120-rh.xlsx',await excel.body());
  const csv=await rh.request.get(base+report+'&handler=Csv&format=resumen');assert.equal(csv.status(),200);
  await rh.screenshot({path:'/tmp/sicom-120-rh.png',fullPage:true});await rh.emulateMedia({media:'print'});await rh.pdf({path:'/tmp/sicom-120-rh.pdf',preferCSSPageSize:true});await rh.emulateMedia({media:'screen'});
  const rhToken=await rh.locator('input[name="__RequestVerificationToken"]').first().inputValue();
  const count=sql('SELECT count(*) FROM "Consumptions"');
  const id=sql('SELECT min("Id") FROM "Consumptions"');
  const deletion=await rh.request.post(base+'/Reports?handler=Delete',{form:{__RequestVerificationToken:rhToken,consumptionId:id,reason:'Prueba de rechazo RH'},maxRedirects:0});assert([302,403].includes(deletion.status()));if(deletion.status()===302)assert(deletion.headers().location.includes('/Denied'));assert.equal(sql('SELECT count(*) FROM "Consumptions" WHERE "IsCancelled"'),'0');
  for(const route of ['/Register','/Register?handler=Lookup&number=40001','/Pickup','/Employees','/Employees?handler=Photo&number=40001','/Users','/Audit','/Feedback','/FeedbackBoard','/FeedbackDetail?id=1']){
   const response=await rh.request.get(base+route,{maxRedirects:0});assert.equal(response.status(),302,route);assert(response.headers().location.includes('/Denied'),route);
  }
  for(const route of ['/Register?handler=Quick','/Pickup?handler=Save','/Employees','/Users','/Feedback']){
   const response=await rh.request.post(base+route,{form:{__RequestVerificationToken:rhToken,Number:'40001',RequestId:randomUUID(),Username:'intruso',Profile:'Administrador'},maxRedirects:0});assert([302,403].includes(response.status()),route);if(response.status()===302)assert(response.headers().location.includes('/Denied'),route);
  }
  assert.equal(sql('SELECT count(*) FROM "Consumptions"'),count);assert.equal(sql(`SELECT count(*) FROM "AspNetUsers" WHERE "UserName"='intruso'`),'0');
  const coord=await login('coord_pruebas');await coord.goto(base+report);assert.equal(await coord.locator('.delete-consumption').count(),3);await coord.goto(base+'/Register');assert.equal(await coord.locator('#ServiceDate').count(),1);
  await admin.goto(base+'/Users?SelectedUser=rh_pruebas');assert.equal(await admin.locator('#Profile').inputValue(),'RecursosHumanos');
  const adminToken=await admin.locator('input[name="__RequestVerificationToken"]').first().inputValue();
  const change=async(Username,Profile,RoomId='')=>admin.request.post(base+'/Users',{form:{__RequestVerificationToken:adminToken,operation:'profile',Username,Profile,RoomId}});
  await change('oper_pruebas','RecursosHumanos','3');assert.equal(sql(`SELECT count(*) FROM "AspNetUserClaims" c JOIN "AspNetUsers" u ON u."Id"=c."UserId" WHERE u."UserName"='oper_pruebas' AND c."ClaimType"='ComedorId'`),'0');
  await change('rh_pruebas','Operador','1');const stale=await rh.request.get(base+report,{maxRedirects:0});assert.equal(stale.status(),302);assert(stale.headers().location.includes('/Login'));
  assert.equal(sql(`SELECT string_agg(r."Name",',') FROM "AspNetUserRoles" ur JOIN "AspNetRoles" r ON r."Id"=ur."RoleId" JOIN "AspNetUsers" u ON u."Id"=ur."UserId" WHERE u."UserName"='rh_pruebas'`),'Operador');
  console.log('PASS: Production sin inicialización; alta RH sin rol previo; tres comedores; filtros; Excel/PDF; rechazo GET/POST y cancelación; menú; Coordinación; cambio de perfil sin permisos residuales y sesión invalidada.');
 }finally{if(browser)await browser.close();await stop();run('dropdb',['-U','comedores','--if-exists',database]);}
})().catch(e=>{console.error(e);process.exitCode=1;});
