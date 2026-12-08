#requires -Version 5.1
[CmdletBinding()]
param(
 [Parameter(Mandatory=$true)][string]$Origen,
 [Parameter(Mandatory=$true)][string]$Proyecto,
 [Parameter(Mandatory=$true)][string]$Respaldo,
 [switch]$SoloRevisar
)
$ErrorActionPreference = 'Stop'
$manifest = @'
{
  "code": [
    {
      "path": "src/Comedores.Web/AppVersion.cs",
      "sha": "B0F915E3939DFB7B6E6399CDDEBB50A7BBAB603E79D4D79EB0C96D2D0F8B99A4",
      "canonical": "B0F915E3939DFB7B6E6399CDDEBB50A7BBAB603E79D4D79EB0C96D2D0F8B99A4",
      "required": false,
      "bases": [
        "B0F915E3939DFB7B6E6399CDDEBB50A7BBAB603E79D4D79EB0C96D2D0F8B99A4"
      ]
    },
    {
      "path": "src/Comedores.Web/Data.cs",
      "sha": "201EBB083BE2071CE86DBACB160FA28FDC8864746E5FC22F9438868B6AA9E5F8",
      "canonical": "201EBB083BE2071CE86DBACB160FA28FDC8864746E5FC22F9438868B6AA9E5F8",
      "required": true,
      "bases": [
        "A4C3CA322A9C5E5CB3B12117EFAA7B578E6B3B5E20455BF483483068BB344DA6"
      ]
    },
    {
      "path": "src/Comedores.Web/MealLimits.cs",
      "sha": "9B68AC2C598904E5BA12970AF0F806CE188FDF6D605EFFBDB171E164B81B3BF3",
      "canonical": "9B68AC2C598904E5BA12970AF0F806CE188FDF6D605EFFBDB171E164B81B3BF3",
      "required": false,
      "bases": []
    },
    {
      "path": "src/Comedores.Web/MealService.cs",
      "sha": "5FBB51FB96763288357A46062FB504EC0A733762ED9EBAA46A14BAB888E37A0F",
      "canonical": "5FBB51FB96763288357A46062FB504EC0A733762ED9EBAA46A14BAB888E37A0F",
      "required": true,
      "bases": [
        "12496F6AF7BFF941D8FA8C4B463CEA7789EE9A37CA4CC93857B7A8F8CD4DB39A"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Pickup.cshtml",
      "sha": "1C9400184B5F6AC453A11040EFBA8C98A86EACC8B2CA26D479266652806EF904",
      "canonical": "1C9400184B5F6AC453A11040EFBA8C98A86EACC8B2CA26D479266652806EF904",
      "required": true,
      "bases": [
        "E3BA53A693B254CECAFE318D689868795C7D53BD944A838DE3C644D1EB35A84C"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Pickup.cshtml.cs",
      "sha": "AD6AB53ABFF74D9C8ADB5A4A8FE0C6CDD59C1758D80596D00043468B2E467C3F",
      "canonical": "AD6AB53ABFF74D9C8ADB5A4A8FE0C6CDD59C1758D80596D00043468B2E467C3F",
      "required": true,
      "bases": [
        "8A33CAA083A0AE5C5A21860209BB2BDBAF6871DAC00306A87C8A0460A6BC8C04"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Register.cshtml",
      "sha": "77CB625CAE7AEB44E565D662BCF1E029A9F68A44E0DBC35440630134E36F81A6",
      "canonical": "77CB625CAE7AEB44E565D662BCF1E029A9F68A44E0DBC35440630134E36F81A6",
      "required": true,
      "bases": [
        "1EA6EE376F9B8946B0F89F551B2BC851E220CDB5CD7D2399082027D645659EDE"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Register.cshtml.cs",
      "sha": "9D23AD1408902D467533F4B232078E560BAC24FECA8E225C1E85DE13D7442D7F",
      "canonical": "9D23AD1408902D467533F4B232078E560BAC24FECA8E225C1E85DE13D7442D7F",
      "required": true,
      "bases": [
        "F532B777CD2871E34EF4F905FBD8F38A314BCD2665CF008558EF32D4B2537A76"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Reports.cshtml",
      "sha": "58F2EBE99D0D2F0ECB66C4A9E7478F70E7B9447D7DD3B8C8A15CA149ACABB032",
      "canonical": "58F2EBE99D0D2F0ECB66C4A9E7478F70E7B9447D7DD3B8C8A15CA149ACABB032",
      "required": true,
      "bases": [
        "F4306FC1B09B7B3D6E7BF7B41D817785794970163DFE394037E0A01B6C73BF44"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Reports.cshtml.cs",
      "sha": "970B3DA2DCAB363B39EA3535E3ACEB46A0EFDD1B59C8E71F45965C291F0CBD2A",
      "canonical": "970B3DA2DCAB363B39EA3535E3ACEB46A0EFDD1B59C8E71F45965C291F0CBD2A",
      "required": true,
      "bases": [
        "D994C015839EFEB252F70A925D6447CDA12E493F4A0354092C96DEEC14E7E490"
      ]
    },
    {
      "path": "src/Comedores.Web/Pages/Shared/_Layout.cshtml",
      "sha": "49AEED1D8489605BB9548E52952DDFC21066B2CF27B7A78F50C816663BBF493C",
      "canonical": "49AEED1D8489605BB9548E52952DDFC21066B2CF27B7A78F50C816663BBF493C",
      "required": true,
      "bases": [
        "5E178A792DF9111C3B1A720F260A34A911E9AB9F6D2398FE0C25AA863330B365",
        "49AEED1D8489605BB9548E52952DDFC21066B2CF27B7A78F50C816663BBF493C"
      ]
    },
    {
      "path": "src/Comedores.Web/PickupService.cs",
      "sha": "08CCD91DACD601E2050873DC4A11D0E014DE5C94530E27423DFCB1E9120B402D",
      "canonical": "08CCD91DACD601E2050873DC4A11D0E014DE5C94530E27423DFCB1E9120B402D",
      "required": true,
      "bases": [
        "4345833543C417FB6C1882C6D61A6624B6EA4ABC1F3300B89491C6CE31DF0356"
      ]
    },
    {
      "path": "src/Comedores.Web/ReportCsv.cs",
      "sha": "993E165A523F95481DD4308C860EDE692F922A0E59C727E6936180E3B0FCBD7C",
      "canonical": "993E165A523F95481DD4308C860EDE692F922A0E59C727E6936180E3B0FCBD7C",
      "required": true,
      "bases": [
        "ACB34A77B5362515790FD63A9F130D30529C0AC830614AF3BC90614A1C51CCC4"
      ]
    },
    {
      "path": "src/Comedores.Web/ReportExcel.cs",
      "sha": "9B30640258486D61ED3687EB1840928EACA84599F8E00D43DD3AA8B197FDB07A",
      "canonical": "9B30640258486D61ED3687EB1840928EACA84599F8E00D43DD3AA8B197FDB07A",
      "required": false,
      "bases": []
    },
    {
      "path": "src/Comedores.Web/ServiceCounter.cs",
      "sha": "514CB98545B0FE5AA30077D9431C2BFECE76A8DDACB4F2AA22C2A921A6640938",
      "canonical": "514CB98545B0FE5AA30077D9431C2BFECE76A8DDACB4F2AA22C2A921A6640938",
      "required": true,
      "bases": [
        "AFC32968A7EB8AB3472B0EBC571921BC329605ADBBE01B02D6FAC9B9869C77E2"
      ]
    },
    {
      "path": "src/Comedores.Web/wwwroot/css/site.css",
      "sha": "629DD543383B1AD6DB09569E9065EE6F4892D907F269090822FBFDB2AC07A0C5",
      "canonical": "629DD543383B1AD6DB09569E9065EE6F4892D907F269090822FBFDB2AC07A0C5",
      "required": true,
      "bases": [
        "9E805DCCFFF461D395149A7D98EF3FE1A700830E03628905B4A260EBB2AE9313"
      ]
    },
    {
      "path": "src/Comedores.Web/wwwroot/js/pickup.js",
      "sha": "6E73ACC466101BB3B45368263AB15222CFA2F40B69D53E05B63980DE6DD75F48",
      "canonical": "6E73ACC466101BB3B45368263AB15222CFA2F40B69D53E05B63980DE6DD75F48",
      "required": true,
      "bases": [
        "C515522119B2B9E70313CB99010B77802DB93CEBA743E3D1C439EA74FB544299"
      ]
    },
    {
      "path": "src/Comedores.Web/wwwroot/js/quick-registration.js",
      "sha": "BC919E95A7E6B8F93BFE7B5696F7087C2DC0E17328D1BD6DE14B3B5587F2F78D",
      "canonical": "BC919E95A7E6B8F93BFE7B5696F7087C2DC0E17328D1BD6DE14B3B5587F2F78D",
      "required": true,
      "bases": [
        "2767640311492A1263B363E3576BF85EB3DDE944327C718B5C6166B69E129844"
      ]
    },
    {
      "path": "src/Comedores.Web/wwwroot/js/service-counter.js",
      "sha": "B223B557EC85D86775A20934313A727FDB64027A62C48732C7001E3F2D3B88EB",
      "canonical": "B223B557EC85D86775A20934313A727FDB64027A62C48732C7001E3F2D3B88EB",
      "required": true,
      "bases": [
        "9C841514EB4736959AD31705CF4AEEE4C3A1644BB4FDBCDF5A1662EE6CF5FDAF"
      ]
    }
  ],
  "docs": [
    "tests/Comedores.Checks/Program.cs",
    "tests/Comedores.Checks/ServiceRulesChecks.cs",
    "tests/browser/export-report.cjs",
    "tests/browser/service-rules.cjs",
    "AGENTS.md",
    "BITACORA.md",
    "README.md",
    "docs/CONTROL-DE-VERSIONES.md",
    "docs/VERSION-1.1-SERVICIOS.md",
    "docs/EXPORTAR-REPORTES.md",
    "docs/GRUPOS-DE-RECOGIDA.md",
    "docs/HORARIOS-Y-CONFIRMACION.md",
    "docs/capturas/1.1/entrega-cenas.png",
    "docs/capturas/1.1/fecha-servicio.png",
    "docs/capturas/1.1/reportes.png"
  ]
}
'@ | ConvertFrom-Json

function Hash-File([string]$Path) { (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash }
function Hash-Text([string]$Path) {
 $text=[System.IO.File]::ReadAllText($Path).Replace("`r`n","`n").Replace("`r","`n")
 $algorithm=[System.Security.Cryptography.SHA256]::Create()
 try { return [BitConverter]::ToString($algorithm.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($text))).Replace('-','') } finally { $algorithm.Dispose() }
}
function Write-Utf8([string]$Path,[string]$Text) { [System.IO.File]::WriteAllText($Path,$Text,(New-Object System.Text.UTF8Encoding($false))) }
$Origen = (Resolve-Path -LiteralPath $Origen).Path
$Proyecto = (Resolve-Path -LiteralPath $Proyecto).Path
$Respaldo = (Resolve-Path -LiteralPath $Respaldo).Path
if ($Origen -eq $Proyecto) { throw 'Origen y proyecto deben ser carpetas diferentes.' }
$programPath = Join-Path $Proyecto 'src/Comedores.Web/Program.cs'
$projectPath = Join-Path $Proyecto 'src/Comedores.Web/Comedores.Web.csproj'
if (!(Test-Path -LiteralPath (Join-Path $Respaldo 'src/Comedores.Web/Program.cs'))) { throw 'El respaldo previo no contiene Program.cs. No se copiaron archivos.' }
$sourceProject = Join-Path $Origen 'src/Comedores.Web/Comedores.Web.csproj'
if (!(Test-Path -LiteralPath $sourceProject) -or !(Test-Path -LiteralPath $projectPath)) { throw 'No se encontro el proyecto web.' }
if ([string](Select-Xml -LiteralPath $sourceProject -XPath '//*[local-name()="Version"]').Node.InnerText -ne '1.1.0') { throw 'El origen no corresponde a SICOM 1.1.0.' }

# Verify the exact source and reject unrecognized local functional edits BEFORE any writes.
$conflicts = @()
foreach ($entry in $manifest.code) {
 $source = Join-Path $Origen $entry.path
 $target = Join-Path $Proyecto $entry.path
 if (!(Test-Path -LiteralPath $source) -or (Hash-File $source) -ne $entry.sha) { throw "Archivo de origen distinto a v1.1.0: $($entry.path). No se copio nada." }
 if (Test-Path -LiteralPath $target) {
  $hash = Hash-Text $target
  if ($hash -ne $entry.canonical -and $entry.bases -notcontains $hash) { $conflicts += $entry.path }
 } elseif ($entry.required) {
  throw "Falta un archivo de la aplicacion actual: $($entry.path). No se copio nada."
 }
}
if ($conflicts.Count -gt 0) {
 Write-Host 'Se detectaron cambios locales que deben integrarse, sin reemplazarlos automaticamente:' -ForegroundColor Yellow
 $conflicts | ForEach-Object { Write-Host "  $_" }
 throw 'Integracion detenida antes de copiar archivos. Comparte esta lista para preparar la integracion de esos cambios.'
}
foreach ($doc in $manifest.docs) { if (!(Test-Path -LiteralPath (Join-Path $Origen $doc))) { throw "Falta documento: $doc" } }

# Keep the user's startup, proxy, private configuration, local dependencies and publish settings.
$program = [System.IO.File]::ReadAllText($programPath)
$csvCondition = [regex]::new('\bhandler\s*==\s*"csv"')
if ($program -notmatch 'handler\s+is\s+""\s+or\s+"csv"\s+or\s+"excel"' -and $program -notmatch 'handler\s*==\s*"excel"') {
 if ($csvCondition.Matches($program).Count -ne 2) { throw 'Program.cs tiene una estructura de auditoria diferente. No se copio nada; comparte este aviso.' }
 $program = $csvCondition.Replace($program,'(handler=="csv"||handler=="excel")')
}
if ($program -notmatch 'handler[^\r\n]*"excel"') { throw 'No se pudo preparar la auditoria de Excel. No se copio nada.' }
$project = [System.IO.File]::ReadAllText($projectPath)
$version = [regex]::new('<Version>[^<]*</Version>')
if ($version.Matches($project).Count -gt 1) { throw 'El proyecto tiene versiones condicionales. No se copio nada.' }
if ($version.IsMatch($project)) { $project = $version.Replace($project,'<Version>1.1.0</Version>') }
else {
 $framework = [regex]::new('</TargetFramework>')
 if ($framework.Matches($project).Count -ne 1) { throw 'Estructura del proyecto no reconocida. No se copio nada.' }
 $project = $framework.Replace($project,'</TargetFramework>'+[Environment]::NewLine+'    <Version>1.1.0</Version>',1)
}
[xml]$projectXml = $project
if ($env:OS -eq 'Windows_NT') {
 $processes = Get-CimInstance Win32_Process -Filter "Name='Comedores.Web.exe' OR Name='dotnet.exe'"
 $running = @($processes | Where-Object {
  ($_.ExecutablePath -and $_.ExecutablePath.StartsWith($Proyecto+[System.IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) -or
  ($_.CommandLine -and $_.CommandLine.Contains($Proyecto) -and $_.CommandLine.Contains('Comedores.Web'))
 })
 if ($running.Count -gt 0) { throw 'SICOM sigue ejecutandose en esta carpeta. Detenlo con Ctrl+C y vuelve a ejecutar. No se copio nada.' }
}
Write-Host "Origen validado: SICOM Web 1.1.0 ($(@($manifest.code).Count) archivos funcionales)."
Write-Host 'Program.cs: se conserva el contenido local y se habilita auditoria para Excel.'
Write-Host 'Proyecto: se conserva su configuracion y se actualiza solamente Version a 1.1.0.'
if ($SoloRevisar) { Write-Host 'REVISION COMPLETADA. No se modificaron archivos.'; return }

# Add a targeted snapshot for this attempt, including an exact list of new files.
$attempt = Join-Path $Respaldo ('integracion-1.1-'+(Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
New-Item -ItemType Directory -Path $attempt -ErrorAction Stop | Out-Null
$paths = @($manifest.code | ForEach-Object { $_.path }) + @($manifest.docs) + @('src/Comedores.Web/Program.cs','src/Comedores.Web/Comedores.Web.csproj')
$paths = @($paths | Select-Object -Unique)
$state = @()
foreach ($relative in $paths) {
 $target = Join-Path $Proyecto $relative
 $existed = Test-Path -LiteralPath $target
 if ($existed) {
  $backup = Join-Path $attempt $relative
  New-Item -ItemType Directory -Path (Split-Path -Parent $backup) -Force | Out-Null
  Copy-Item -LiteralPath $target -Destination $backup -Force
 }
 $state += [pscustomobject]@{Path=$relative;Existed=$existed}
}
$state | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $attempt 'archivos-previos.json') -Encoding UTF8
try {
 foreach ($relative in @($manifest.code | ForEach-Object {$_.path}) + @($manifest.docs)) {
  $target = Join-Path $Proyecto $relative
  New-Item -ItemType Directory -Path (Split-Path -Parent $target) -Force | Out-Null
  Copy-Item -LiteralPath (Join-Path $Origen $relative) -Destination $target -Force
 }
 Write-Utf8 $programPath $program
 Write-Utf8 $projectPath $project
 foreach ($entry in $manifest.code) { if ((Hash-File (Join-Path $Proyecto $entry.path)) -ne $entry.sha) { throw "Copia incompleta: $($entry.path)" } }
 Write-Host ''
 Write-Host 'ACTUALIZACION DE CODIGO COMPLETADA: SICOM Web 1.1' -ForegroundColor Green
 Write-Host "Respaldo adicional de esta integracion: $attempt"
 Write-Host 'Se conservaron las conexiones, fotos, .local y scripts de arranque.'
 Write-Host 'No se inicio la aplicacion, no se ejecuto SQL y no se modifico produccion.'
 Write-Host 'Siguiente paso: compilar el proyecto y revisar el resultado antes de arrancar.'
} catch {
 $failure = $_.Exception.Message
 foreach ($item in $state) {
  $target = Join-Path $Proyecto $item.Path
  if ($item.Existed) { Copy-Item -LiteralPath (Join-Path $attempt $item.Path) -Destination $target -Force }
  elseif (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Force }
 }
 throw "Se revirtieron los archivos de este intento. Causa: $failure. Respaldo: $attempt"
}
