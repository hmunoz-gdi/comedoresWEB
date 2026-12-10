# Bitácora de SICOM Web

## 1.2.0 — Recursos Humanos (10 de diciembre de 2026)

- **Solicitud:** perfil exclusivo de reportes para RH; probar antes de publicar. Ventana solicitada antes de las 13:00 y servicio de comida a las 14:00 (Ciudad de México).
- **Estado previo confirmado:** 1.1.3 instalada en producción el 9 de diciembre, servicio/HTTP/Nginx/imágenes/conteos comprobados y confirmación del usuario. Respaldo restaurado en clúster independiente antes de instalar.
- **Resultado:** rol RecursosHumanos con reportes globales y sin captura/cancelación/catálogo/administración/auditoría/comentarios. Alta del rol desde Usuarios al asignarlo; producción sin inicialización de esquema ni semillas.
- **Verificación:** compilación sin errores/advertencias; prueba aislada en Production con rol inicialmente ausente, alta administrativa, tres comedores, filtros, XLSX/PDF, rechazo GET/POST y cancelación, Coordinación y revocación de sesión al cambiar perfil. Regresión integral de servicios y 12 verificaciones del libro correctas. Parche PowerShell probado en copias temporales, con preservación, repetición y bloqueo de conflictos.
- **Entrega:** código `185133c`, etiqueta `v1.2.0`; paquete Linux 57 archivos en rama `entregas/sicom-1.2.0`, commit `c733734`. Descarga pública completa contrastada con SHA256 `775ecb4d557ca49da3ea8152414b16c85d07861e402c3de74a74f612c79c56c4`. La prueba integral también pasó sobre ese binario publicado en modo Production con base temporal.
- **Aviso existente de dependencias:** NU1902, GHSA-47j5-f64q-w7xc, procesamiento de passkeys de Identity; SICOM implementa inicio con contraseña, sin flujo de passkeys. No se actualizó la plataforma ni se silenció la advertencia en esta entrega. Revisión de mantenimiento pendiente.
- **Estado:** paquete y parche preparados y verificados. Sin integración en Windows ni despliegue 1.2.0 en producción.

## 1.1.3 — formato institucional de reportes (9 de diciembre de 2026)

- **Solicitud:** reproducir la referencia visual enviada: libro con hojas Resumen y Detalle, encabezados institucionales, periodo, totales por comedor y columnas independientes.
- **Resultado:** el botón existente de resumen XLSX genera ambas hojas. Resumen cuenta filas agrupadas como Registros, servicios por tipo, adicionales y para llevar; estos dos últimos son subconjuntos, no consumos nuevos. Detalle conserva las 19 columnas, responsable de entrega, todas las horas históricas, primera/segunda cena y captura retroactiva. Filtros, bandas alternadas, números nativos, encabezados inmovilizados y orientación horizontal.
- **PDF:** la vista imprimible incorpora Resumen por comedor antes del detalle; desayuno/comida y sus horarios pasan a columnas separadas. Se mantienen exactamente los dos botones autorizados.
- **Datos:** sin cambios de esquema, cuentas, conexiones o reglas de consumo; sin acceso a producción. No se incorporan datos personales de las capturas a las pruebas.
- **Verificación:** compilación correcta; 12 comprobaciones específicas con datos ficticios (totales, cancelados, agrupación, históricos, fechas, texto y archivo vacío) y lectura independiente con openpyxl. Prueba integral en navegador correcta, incluyendo los dos botones, resumen/detalle, permisos y cuatro tamaños. PDF horizontal generado y revisado visualmente sin recorte lateral del detalle.
- **Estado actualizado el 10 de diciembre:** instalación 1.1.3 guiada y confirmada el 9 de diciembre: respaldo, restauración aislada, instalación y verificación de servicio, HTTP/Nginx, imágenes y conteos; el usuario confirmó el resultado. Preservar los cambios locales de arranque realizados por Codex en Windows.


## 1.1.2 — paquete preparado (9 de diciembre de 2026)

- **Solicitud:** dejar únicamente Imprimir / guardar PDF y Exportar resumen Excel (.xlsx) en la pantalla de reportes de servicios; preparar paquete de producción.
- **Alcance:** simplificar las acciones visibles, manteniendo los filtros, el resumen y los permisos. Conservar límites globales, avisos y cantidades propias de 1.1.1.
- **Verificación:** compilación y prueba integral correctas; paquete Release arrancado en Production con base temporal, validando HTTP, proxy de un salto, versión, PDF, Excel e imágenes. TAR contrastado con manifiesto y sin configuración privada.
- **Entrega:** [guía de publicación](docs/PUBLICACION-1.1.2.md), manifiesto y SHA256. Paquete publicado en la rama `entregas/sicom-1.1.2` (commit `094da88`), descarga contrastada con SHA256. El paquete conserva las variantes locales revisadas y los ajustes de proxy/HTTP existentes.
- **Estado:** preparado para transferir e instalar con el usuario; no instalado en producción ni integrado como 1.1.2 en Windows.

## 1.1.1 — verificada en desarrollo (8 de diciembre de 2026)

- **Solicitud:** mostrar una ventana de advertencia al alcanzar el máximo, con un único botón Aceptar; mantener el bloqueo. Mostrar la cantidad propia del responsable de forma visible, permitiendo dos solamente en cena.
- **Estado conocido de 1.1 local:** el usuario confirmó copia selectiva con seis ajustes preservados, compilación correcta y respaldo de la base local creado/listado. Se proporcionó el arranque local; no se recibió evidencia de despliegue en producción de 1.1.
- **Resultado:** ventana con Aceptar al exceder el máximo, sin permitir continuar; cantidad propia visible y opción doble sólo en cena.
- **Verificación:** compilación sin errores ni advertencias, 187 comprobaciones .NET y prueba integral de navegador tanto en el código común como en la copia fusionada con ajustes locales; parche sobre copias normales y con ajustes revisados, con preservación, idempotencia, bloqueo de conflictos y rollback.
- **Referencia:** etiqueta `v1.1.1`; [guía de la corrección](docs/VERSION-1.1.1-AVISOS.md).
- **Estado de esta corrección:** pendiente de aplicar y compilar en Windows; no instalada en producción.

## Apoyo a la integración local de 1.1 — 8 de diciembre de 2026

- El usuario descargó y extrajo el ZIP `v1.1.0` en una carpeta separada y confirmó el respaldo previo del código local.
- Se añade [un script de copia selectiva](docs/INTEGRAR-1.1-WINDOWS.md) para conservar los ajustes locales de `Program.cs`, proyecto, arranque y configuración privada. Detecta conflictos antes de copiar, crea respaldo adicional y revierte el intento ante fallo.
- Pruebas realizadas sobre copias temporales, sin bases reales: revisión sin cambios, BOM/CRLF, preservación de ajustes, reejecución, conflicto y rollback.
- Este apoyo no altera la etiqueta `v1.1.0`. La ejecución y compilación en Windows del usuario siguen pendientes; producción no se modifica.

## Integración revisada de ajustes locales — 8 de diciembre de 2026

- La primera ejecución del integrador en Windows se detuvo antes de copiar al detectar seis archivos distintos de las referencias conocidas. El usuario compartió únicamente esos archivos para comparar.
- Se conserva el conteo agrupado local, el orden de estilos, la carga desactivada del script global de selección de texto y los ajustes del contador, combinándolos con límites, cantidades, fechas y exportaciones de 1.1.
- El integrador incluye variantes revisadas para huellas concretas; no fuerza cambios desconocidos ni modifica `MealTypes.cs`, arranque o configuración privada. El ZIP y la etiqueta `v1.1.0` siguen intactos.
- Verificación: copias temporales con los seis archivos recibidos, preservación, revisión sin escritura, reejecución y bloqueo de nuevas ediciones. La aplicación fusionada compiló y pasó 185 comprobaciones .NET y la prueba integral en navegador (cuatro tamaños, perfiles, límites, fechas, cantidades y exportaciones). Un fallo simulado después de fusionar revierte exactamente los originales recibidos.
- Estado real: nueva ejecución en Windows y compilación local pendientes; no se modificó producción.

## 1.1.0 — verificada en desarrollo (8 de diciembre de 2026)

- **Solicitud:** máximo de cuatro servicios diarios por empleado entre todos los comedores: un desayuno, una comida y hasta dos cenas. Cambiar «recoge/recogida» por «responsable de entrega/entrega». En un grupo de cena el responsable puede incluir dos propias; cada compañero recibe una por entrega (respuesta confirmada por el usuario).
- **Captura retroactiva:** Coordinación puede seleccionar hoy o una fecha pasada; Operación no puede alterar la fecha. Conservar la hora de captura y la auditoría real, diferenciadas de la fecha del servicio.
- **Reportes:** exportación a Excel con datos en columnas y desglose de las dos cenas.
- **Resultado:** límites aplicados en registro individual y grupos; opción de dos cenas propias sólo en cena; vocabulario de entrega; fecha de servicio pasada para Coordinación; contador por fecha; exportación nativa XLSX y CSV con separador, con columnas de cenas y captura.
- **Pruebas:** 185 comprobaciones .NET y prueba integral en navegador para Operación/Coordinación y cuatro tamaños de pantalla, más regresión del módulo de comentarios; compilación con 0 errores y 0 advertencias; XLSX abierto con lector independiente.
- **Referencia:** etiqueta de código `v1.1.0`. [Guía y capturas](docs/VERSION-1.1-SERVICIOS.md).
- **Estado:** verificada en desarrollo; sin integración local ni despliegue en producción.
- **Protección de datos:** no eliminar ni corregir automáticamente históricos que excedan los nuevos límites; contar servicios vigentes y conservar cancelaciones y consecutivos.

## 1.0 — referencia inicial del control de versiones

- **Registro:** 8 de diciembre de 2026, fecha de Ciudad de México.
- **Versión técnica:** 1.0.0.
- **Solicitud:** conservar una referencia de la aplicación web y llevar bitácoras de los cambios siguientes; continuar la colaboración desde el chat y usar Codex en VSCodium cuando sea necesario para integrar, probar o preparar publicaciones en el equipo local.
- **Código funcional de partida:** `16dcad5fe38d44d23ccd6e9e519a116e5632778d`.
- **Cambio de esta entrega:** versión explícita en el proyecto, versión visible en el pie de página y documentación del procedimiento de cambios. El pie deja de identificar como «Entorno de desarrollo» todas las instalaciones; el número identifica código y no confirma el ambiente ni un despliegue.
- **Datos y configuración:** sin cambios de esquema, sin SQL sobre bases reales y sin cambios en conexiones, cuentas, fotografías o configuración privada.
- **Pruebas de esta entrega:** compilación .NET 10 completada con 0 errores y 0 advertencias; metadatos generados verificados como 1.0.0 / ensamblado 1.0.0.0; revisión de diferencias sin errores de formato. No se ejecutó la aplicación contra bases reales.
- **Referencia de código:** etiqueta `v1.0.0` para esta entrega.
- **Despliegue de esta entrega:** pendiente de integración local; no instalada en producción por este registro.

### Funcionalidad incluida en la referencia 1.0

- Acceso por perfiles: Operador, Catálogo, Coordinador y Administrador.
- Consulta de empleado, nombre y fotografías; administración del catálogo.
- Registro de servicios con comedor, horarios, servicios adicionales y confirmación de repeticiones.
- Recogidas en grupo y reportes operativos.
- Historial de movimientos y administración de usuarios.
- Quejas, sugerencias y reconocimientos desde la sesión del operador; tema y mensaje de 10 a 500 caracteres.
- Nombre y foto pequeña en la consulta del comensal, grid y detalle del comentario.
- Tablero, filtros, gráficas, CSV y atención por folio para Coordinación y Administración.
- Estados de comentarios con colores: Pendiente (ámbar), En atención (azul) y Resuelto (verde).

### Antecedentes de producción — referencias de la conversación

El 25 de noviembre se verificó el arranque del módulo en producción, con tablas nuevas y datos existentes conservados. Después se preparó localmente una publicación para corregir las imágenes del inicio. Su instalación fue guiada en el chat, pero no se recibió la comprobación final del arranque de ese paquete. No se ha inspeccionado el servidor el 8 de diciembre. La etiqueta de código 1.0 no certifica el contenido exacto instalado ni reemplaza el manifiesto del servidor.

Los cambios específicos de la publicación local (por ejemplo, ForwardedHeaders y la preparación de imágenes) deben preservarse y compararse al preparar nuevas publicaciones. Los videos y correos de presentación son material separado; no cambian la versión de la aplicación.

## Formato para cada entrega siguiente

- Versión y fecha.
- Solicitud y resultado esperado para el usuario.
- Cambios realizados y archivos o módulos afectados.
- Impacto en datos y configuración, si existe.
- Pruebas realizadas y resultado; pendientes o limitaciones.
- Commit y etiqueta de referencia.
- Estado en desarrollo, equipo local y producción, con fecha y evidencia de cada despliegue.
- Respaldo y procedimiento de reversión cuando corresponda, sin registrar secretos ni datos personales.

No marcar una entrega como instalada en producción sólo porque compila, tiene commit o se generó un paquete.
