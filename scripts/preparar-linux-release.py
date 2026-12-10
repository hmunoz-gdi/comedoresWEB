#!/usr/bin/env python3
"""Prepara una publicacion Linux revisable; no conecta ni modifica el servidor.
Ejecutar desde un checkout limpio. --dotnet permite seleccionar el SDK local.
"""
from pathlib import Path
import argparse,subprocess,tempfile,tarfile,io,json,re,base64,hashlib,datetime,shutil,os

def main():
 parser=argparse.ArgumentParser();parser.add_argument('--dotnet',default='dotnet');parser.add_argument('--output',required=True);args=parser.parse_args()
 repo=Path(__file__).resolve().parent.parent
 def git(*params):return subprocess.check_output(['git',*params],cwd=repo)
 if git('status','--porcelain').strip():raise SystemExit('Se requiere checkout limpio para identificar exactamente el codigo publicado.')
 commit=git('rev-parse','HEAD').decode().strip();destination=Path(args.output).resolve();destination.mkdir(parents=True,exist_ok=True)
 with tempfile.TemporaryDirectory(prefix='sicom-release-') as temporary:
  source=Path(temporary)/'source';published=Path(temporary)/'publicacion';source.mkdir()
  with tarfile.open(fileobj=io.BytesIO(git('archive',commit))) as archive:archive.extractall(source,filter='data')
  project=source/'src/Comedores.Web/Comedores.Web.csproj'
  version=re.search(r'<Version>([^<]+)</Version>',project.read_text()).group(1)
  # Reviewed local variants: no private settings, photographs or real data.
  helper=git('show','4919a78212fe443d0bce0234fbe19d8fa8c08ee5:scripts/integrar-v1.1-windows.ps1').decode('utf-8-sig')
  local=json.loads(re.search(r"\$manifest = @'\n(.*?)\n'@ \| ConvertFrom-Json",helper,re.S).group(1))
  variants={}
  for rel in ['src/Comedores.Web/Pages/Shared/_Layout.cshtml','src/Comedores.Web/wwwroot/js/service-counter.js']:
   entry=next(e for e in local['code'] if e['path']==rel);data=base64.b64decode(entry['local']['data']);assert hashlib.sha256(data).hexdigest().upper()==entry['local']['sha'];variants[rel]=data
  patch=git('show','9a677cb0cab02a4d204e487cfb705f969aab443d:scripts/actualizar-v1.1.1-windows.ps1').decode('utf-8-sig')
  entries=json.loads(re.search(r"\$entries=@'\n(.*?)\n'@\|ConvertFrom-Json",patch,re.S).group(1))
  for rel in ['src/Comedores.Web/MealService.cs','src/Comedores.Web/PickupService.cs','src/Comedores.Web/wwwroot/css/site.css']:
   entry=next(e for e in entries if e['path']==rel);variant=entry['variants'][1];data=base64.b64decode(variant['data']);assert hashlib.sha256(data).hexdigest().upper()==variant['sha'];variants[rel]=data
  for rel,data in variants.items():(source/rel).write_bytes(data)
  # Match the existing reverse proxy: only loopback, one hop, HTTP preserved.
  program=source/'src/Comedores.Web/Program.cs';text=program.read_text()
  anchor='var app = builder.Build();';assert text.count(anchor)==1
  setup='''builder.Services.Configure<Microsoft.AspNetCore.Builder.ForwardedHeadersOptions>(options=>{
 options.ForwardedHeaders=Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor|Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto;
 options.KnownIPNetworks.Clear();options.KnownProxies.Clear();options.KnownProxies.Add(System.Net.IPAddress.Loopback);options.ForwardLimit=1;
});
'''
  text=text.replace(anchor,setup+anchor+'\nif(app.Environment.IsProduction())app.UseForwardedHeaders();')
  assert text.count('app.UseHttpsRedirection();')==1;text=text.replace('app.UseHttpsRedirection();','')
  program.write_text(text)
  subprocess.run([args.dotnet,'publish',str(project),'-c','Release','-r','linux-x64','--self-contained','false','-p:UseAppHost=false','-o',str(published)],cwd=source,check=True)
  for file in published.rglob('*'):
   if file.is_file() and file.name.lower().startswith('appsettings') and file.suffix.lower()=='.json':file.unlink()
  for name in ['Comedores.Web.dll','Comedores.Web.deps.json','Comedores.Web.runtimeconfig.json','wwwroot/images/comedor-personal.webp','wwwroot/images/comida-institucional.webp']:
   if not (published/name).is_file() or (published/name).stat().st_size==0:raise RuntimeError('Falta archivo publicado: '+name)
  index=(source/'src/Comedores.Web/Pages/Index.cshtml').read_text();assert '<img src="~/images/comedor-personal.webp"' in index
  if (published/'Comedores.Web').exists():raise RuntimeError('No debe incluir apphost')
  for file in published.rglob('*'):
   rel=file.relative_to(published)
   if file.is_file() and (any(p.lower() in {'.local','fotos','.git'} for p in rel.parts) or file.suffix.lower() in {'.dump','.sql','.env'} or file.name.lower().startswith('appsettings')):raise RuntimeError('Archivo excluido presente: '+str(rel))
  manifest={'producto':'SICOM Web','version':version,'commit':commit,'publicado_utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'plataforma':'linux-x64','framework_dependiente':'Microsoft.AspNetCore.App 10.0','use_apphost':False,'ajustes_publicacion':{'ForwardedHeaders':'XForwardedFor + XForwardedProto antes de autenticacion, proxy 127.0.0.1, ForwardLimit=1','HTTP':'sin redireccion nueva a HTTPS','variantes_locales_revisadas':{name:hashlib.sha256(data).hexdigest() for name,data in variants.items()}},'inicializacion_automatica_produccion':False,'configuracion_privada_incluida':False,'datos_y_fotos_personales_incluidos':False,'archivos':{str(p.relative_to(published)):hashlib.sha256(p.read_bytes()).hexdigest() for p in sorted(published.rglob('*')) if p.is_file()},'despliegue':'pendiente; este proceso no contacta el servidor'}
  archive=destination/f'sicom-linux-{version}.tar.gz'
  if archive.exists():raise RuntimeError('El destino ya contiene un paquete. Usa una carpeta nueva para no sobrescribirlo.')
  with tarfile.open(archive,'w:gz') as tar:
   for file in sorted(published.iterdir()):tar.add(file,arcname='./'+file.name)
  digest=hashlib.sha256(archive.read_bytes()).hexdigest();manifest['sha256_paquete']=digest
  (destination/(archive.name+'.sha256')).write_text(digest+'  '+archive.name+'\n')
  (destination/'MANIFIESTO.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2))
  # Keep an unpacked copy for a local isolated Production-mode smoke test.
  shutil.copytree(published,destination/'publicacion-verificacion')
  (destination/'Program-publicacion.cs.txt').write_text(text)
  print('Paquete:',archive);print('SHA256:',digest)
if __name__=='__main__':main()
