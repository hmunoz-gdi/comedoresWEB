# Integrar SICOM 1.1 en Windows desde el ZIP

Este apoyo de integración no cambia el código de la versión `v1.1.0` ni mueve esa etiqueta. Se publica por separado para copiar sólo los archivos necesarios al proyecto local del usuario.

Requisitos: extraer el ZIP `v1.1.0` en una carpeta separada, detener la aplicación local y completar primero el respaldo de código. El script no arranca SICOM, no ejecuta SQL, no despliega en producción y no modifica el arranque ni la configuración privada.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\integrar-v1.1-windows.ps1 -Origen 'C:\ruta\extraida\comedoresWEB-1.1.0' -Proyecto 'C:\ruta\proyecto-actual' -Respaldo 'C:\ruta\respaldo-codigo'
```

La ruta del script corresponde al archivo descargado de esta entrega de integración. No está incluido en el ZIP original `v1.1.0`. Añadir `-SoloRevisar` permite validar sin copiar.

## Qué hace

- Comprueba la versión y las huellas exactas del código de origen.
- Compara los archivos funcionales existentes con el código conocido de `16dcad5`, la referencia 1.0 y la entrega 1.1. Ignora sólo diferencias de BOM y finales de línea. Ante cambios locales desconocidos se detiene antes de escribir y muestra sus rutas.
- Conserva `Program.cs` y sólo habilita la auditoría de exportaciones Excel en la estructura conocida. Si no reconoce esa estructura, se detiene. No agrega ni elimina configuración de proxy.
- Conserva el proyecto y actualiza únicamente `<Version>` a `1.1.0`.
- Copia una lista explícita del código, pruebas y documentos de la entrega; no sustituye carpetas completas.
- Genera dentro del respaldo una copia adicional de cada archivo que va a cambiar y una lista de los archivos previamente inexistentes.
- Si falla la copia, restaura los archivos de ese intento y elimina sólo los archivos nuevos de esa lista. No elimina archivos del usuario fuera de la lista.

No modifica `appsettings*.json`, `.local`, fotos, scripts de arranque, herramientas privadas ni directorios de publicación. Al cerrar la integración se debe compilar y revisar el resultado antes de iniciar la aplicación contra la base local.

## Verificación del apoyo de integración

Probado con PowerShell 7.4 en Linux sobre copias temporales del código, sin bases de datos: revisión sin escritura, compatibilidad BOM/CRLF, preservación de ajustes locales de Program/proyecto/configuración/scripts/fotos, reejecución idempotente, rechazo de conflicto y rollback ante fallo simulado durante la copia. La comprobación de procesos de Windows se ejecuta sólo en Windows. No se declara una prueba real en el equipo del usuario hasta recibir su resultado. El script utiliza sintaxis y comandos compatibles con Windows PowerShell 5.1.

## Ajustes locales comparados el 8 de diciembre de 2026

Se revisaron los seis archivos que detuvieron la primera copia. El integrador reconoce solamente sus huellas conocidas y entrega las variantes fusionadas incorporadas dentro del propio script; no necesita cambiar ni volver a extraer el ZIP `v1.1.0`.

- `MealService.cs` y `PickupService.cs`: conservan el conteo agrupado local y lo combinan con la validación común de límites, cantidades propias y fecha de servicio de 1.1. La función auxiliar local de `MealTypes.cs` no se modifica ni elimina; las nuevas validaciones utilizan `MealLimits`.
- `Register.cshtml`: conserva la regla local de cuatro servicios y la hace explícita como un desayuno, una comida y dos cenas, agregando la fecha de servicio.
- `_Layout.cshtml`: mantiene desactivada la carga global de `text-inputs.js`, como en la copia local recibida, y añade la versión visible.
- `site.css`: conserva el orden y contenido de estilos locales; sólo actualiza el texto visible «recogida» a «entrega».
- `service-counter.js`: conserva la búsqueda de elementos dentro del componente y la actualización manual de comedor/servicio; agrega fecha de servicio y la notificación de cambio de tipo para las cantidades de cena.

El perfil no incluye fotos, configuración, contraseñas ni datos de bases. Cualquier edición posterior desconocida se sigue rechazando antes de copiar. Se conserva la reversión y la idempotencia. No se mueve la etiqueta `v1.1.0` ni se afirma que la integración ya esté aplicada en el equipo local.

Validación del perfil fusionado: 185 comprobaciones .NET y prueba integral de navegador con cuatro tamaños de pantalla completadas sobre una copia temporal integrada, además de rollback exacto después de un fallo simulado posterior a escribir las variantes. Estas pruebas no equivalen a una ejecución ya confirmada en el Windows del usuario.
