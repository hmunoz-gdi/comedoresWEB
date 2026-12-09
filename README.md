# Sistema Integral de Comedores

**SICOM Web 1.1.2** · Versión técnica `1.1.2` · Referencia anterior conservada en `v1.0.0`. [Bitácora de cambios](BITACORA.md) · [Control de versiones y forma de trabajo](docs/CONTROL-DE-VERSIONES.md). El estado de despliegue se registra por separado en la bitácora.

Primer incremento de una aplicación nueva en ASP.NET Core 10, Razor Pages, C#, Entity Framework Core y PostgreSQL. Las capturas y el VB6 se usan como referencia funcional. No se importaron empleados ni credenciales de los archivos enviados.

## Funcionalidad disponible

- Acceso y cierre de sesión con ASP.NET Core Identity, contraseña con hash, bloqueo por intentos y protección antifalsificación en formularios.
- Consulta de empleado y registro de consumo según IP autorizada y horario del comedor.
- Consecutivo diario del empleado entre todos los comedores; desde el segundo se identifica como adicional, incluyendo turno especial. Se guarda el turno especial del momento, operador y ubicación. No se calculan cobros ni exenciones.
- Reenvíos de una misma solicitud no duplican consumos. Registros simultáneos de un empleado se serializan en PostgreSQL.
- Reporte por fechas inclusivas, comedor/GLOBAL y categoría, resumen de cantidades y todas las horas por empleado/día/comedor, adicionales y turno especial. Detalle de cada consumo e impresión mediante el navegador (incluye guardar PDF).

## Ejecutar en desarrollo

Requisitos: SDK .NET 10, Docker con daemon activo, Python 3 para las comprobaciones. En este entorno el SDK está en `/workspace/.dotnet`; el script lo activa si es necesario.

Desde la raíz del repositorio:

```bash
./scripts/dev.sh
```

El script inicia PostgreSQL 17, espera a que esté disponible e inicia la aplicación en el puerto local 5080. Usuario: `sagdi`. La contraseña aleatoria se conserva en `.local/demo-password`, archivo ignorado por Git. No publicar ese archivo ni sus valores. PostgreSQL está expuesto exclusivamente en loopback con autenticación de confianza para este desarrollo; no es una configuración de producción.

Empleados ficticios: `40001` (sin turno especial), `49001` (con turno especial). El script asigna una IP demo de SUBESTACION; la anulación de IP solo funciona en Development. Para probar otro comedor: `Demo__TerminalIp=172.16.60.54 ./scripts/dev.sh`. Por defecto se usa la hora real del servidor convertida a America/Mexico_City.

Los consumos de prueba persisten en el contenedor. No eliminarlo sin respaldo si interesa conservarlos. Las tablas se crean con `EnsureCreated` únicamente en Development; los cambios futuros al esquema necesitan migraciones antes de usar datos reales.

## Validar

```bash
export PATH="/workspace/.dotnet:$PATH"
export DOTNET_CLI_HOME=/workspace/.dotnet-home
export NUGET_PACKAGES=/workspace/.nuget/packages
dotnet build src/Comedores.Web
dotnet run --project tests/Comedores.Checks
```

Las comprobaciones crean una base temporal independiente, prueban transacciones reales y la eliminan al terminar. No modifican la base de desarrollo. Requieren PostgreSQL iniciado por `dev.sh`.

Para la prueba HTTP, arrancar el servidor con una hora de prueba dentro del desayuno:

```bash
Demo__Now=2026-10-19T14:30:00Z ./scripts/dev.sh
python3 scripts/smoke.py
```

Esta prueba sí agrega un consumo del empleado ficticio 40001 a la base de desarrollo. Comprueba login, autorización, consulta, registro, idempotencia y filtros. Al terminar, reiniciar sin `Demo__Now` para volver a la hora real. Las anulaciones Demo no funcionan fuera de Development.

## Corrección 1.1.2

La pantalla de reportes de servicios muestra únicamente **Imprimir / guardar PDF** y **Exportar resumen Excel (.xlsx)**. Paquete de producción preparado por separado; instalación pendiente.

## Corrección 1.1.1

[Aviso de máximo y cantidad propia visible](docs/VERSION-1.1.1-AVISOS.md). Ventana con Aceptar al exceder cupos; selector propio visible y dos servicios sólo en cena. Integración local y producción pendientes.

## Cambios de la versión 1.1

[Guía de límites, entregas, fechas pasadas y Excel](docs/VERSION-1.1-SERVICIOS.md). Desarrollo verificado; integración local y producción pendientes.

## Reglas confirmadas

- SUBESTACION y PLATAFORMA: desayuno 08:00–11:00, comida 14:00–18:00, cena 20:30–22:00.
- CREI: desayuno 08:00–11:00, comida 14:00–18:00, cena 19:00–22:00. Se incluyen los extremos.
- Corporativo: número menor de 40000; Operativo: 40000–48999; Mando: desde 49000.
- El primer consumo del día es el primero; los siguientes son adicionales. Máximo vigente por empleado y fecha, sumando todos los comedores: un desayuno, una comida y dos cenas. Sólo la segunda cena requiere confirmación. Otra área determina calificación y cobro.
- IP conocidas: SUBESTACION 172.16.66.230; PLATAFORMA 172.16.60.54; CREI 172.16.70.68, 172.18.208.1 y 172.18.219.13. PRB, JONAS y ANTES_SUB quedan sin habilitar hasta confirmar su correspondencia.
- No se confía en cabeceras X-Forwarded-For arbitrarias. En despliegue con proxy será necesario configurar proxies confiables y verificar que la IP del cliente se conserve.

## Pendientes antes del uso real

- Confirmar el significado de EMP_STATUS (no importar 0/1 como activo sin confirmación). Los empleados ficticios tienen habilitación explícita.
- Definir e implementar validación del horario laboral individual de RH, integración/actualización del catálogo y fotos.
- Captura extemporánea con autorización y motivo; definir cómo reordenar consumos y adicionales cuando se registra una fecha pasada.
- Administración de usuarios, roles y permisos por módulo. En este incremento todos los usuarios autenticados tienen las mismas funciones de operador.
- Migraciones versionadas, pruebas de despliegue, gestión de secretos, HTTPS, configuración de proxy y respaldos. No desplegar esta configuración de desarrollo a la red del AICM.
- Confirmar licencia del código propio con la organización antes de publicarlo. El stack es de código abierto; no se ha asignado una licencia al código institucional sin autorización.

El logo institucional no se incluye: usar un recurso autorizado. La cabecera emplea texto en esta versión. Las dependencias mantienen las licencias de sus autores.

## Guías para compartir

En [docs](docs/README.md) están la guía rápida ilustrada para el equipo y la propuesta para presentar el avance a jefatura, en PDF, Word y lectura web.

## Perfil propio y fotografías

Se puede agregar un perfil local y mostrar JPG/PNG sin subir datos a GitHub. Consulta [Perfil y fotos](docs/PERFIL-Y-FOTOS.md). Los perfiles existentes no se sobrescriben y la carpeta `.local` está excluida del repositorio.

## Limpiar pruebas y cargar el catálogo

Procedimiento local con respaldo y transacción: [Reiniciar catálogo](docs/REINICIAR-CATALOGO.md). Conserva cuentas, comedores y horarios. No es un proceso de actualización periódica: vacía consumos de forma intencional.

## Registro ágil y fotos en red

[Guía del registro rápido](docs/REGISTRO-RAPIDO.md): número + Enter para consultar, Enter para confirmar y campo preparado para el siguiente. `iniciar-windows.ps1 -RutaFotos` permite configurar una carpeta de fotos externa sin publicarla.

## Horarios y confirmación de repetidos

[Reglas y comprobación](docs/HORARIOS-Y-CONFIRMACION.md). El arranque Windows usa hora real por defecto; la simulación requiere `-SimularDesayuno` y se anuncia en pantalla. Al repetir segmento se pide Continuar/Cancelar, contando todos los comedores.

## Reloj visible en línea

[Marquesina y reloj](docs/RELOJ-EN-LINEA.md): segundos y fecha completa, sincronización con el servidor y servicio vigente; el desplazamiento se puede pausar sin detener el reloj.

## Vista horizontal

[Pantalla compacta y diálogo fuera de horario](docs/PANTALLA-HORIZONTAL.md). Captura a la izquierda, foto/datos a la derecha y reloj compacto; el rechazo por horario se presenta en un cuadro que devuelve el foco al número.

- [Empleados y fotografía con webcam](docs/EMPLEADOS-Y-CAMARA.md)

- [Perfiles y usuarios](docs/PERFILES-Y-USUARIOS.md)

- [Bloqueo de cuentas y desbloqueo administrativo](docs/BLOQUEO-Y-DESBLOQUEO.md)

- [Acceso de operadores por IP y comedor](docs/ACCESO-POR-IP.md)

- [Exportar reportes a CSV y abrirlos en Excel](docs/EXPORTAR-REPORTES.md)

- [Contador del servicio, búsqueda por empleado y eliminación con auditoría](docs/CONTADOR-Y-REPORTES.md).

- [Diálogos de empleado no encontrado y grupos de recogida](docs/GRUPOS-DE-RECOGIDA.md).

- [Aviso diferenciado de empleado dado de baja](docs/AVISO-EMPLEADO-BAJA.md).

- [Preparación de publicación en 172.16.2.12 — lunes 23/11/2026](docs/PUBLICACION-172.16.2.12.md).

- [Auditoría administrativa, crédito lateral y ajuste de CREI](docs/AUDITORIA-Y-CREI.md).

- [Renombrar la misma cuenta demo a sagdi en local y producción](docs/RENOMBRAR-DEMO-SAGDI.md).

- [Quejas, sugerencias, reconocimientos y tablero de atención al comensal](docs/QUEJAS-SUGERENCIAS-RECONOCIMIENTOS.md).
