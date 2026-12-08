# Control de versiones y forma de trabajo

La referencia inicial es **SICOM Web 1.0**, versión técnica **1.0.0**. El usuario coordina los cambios desde el chat. Codex en VSCodium se utiliza cuando se requiere actuar sobre los archivos privados o herramientas de su equipo; se proporcionan instrucciones concretas y se avanza con sus resultados.

## Numeración

- **1.0.1, 1.0.2…:** correcciones de la versión 1.0.
- **1.1.0, 1.2.0…:** nuevas funcionalidades compatibles.
- **2.0.0:** cambios de alcance mayor que requieran una transición específica.

El proyecto `src/Comedores.Web/Comedores.Web.csproj` contiene `<Version>`. El pie muestra esa versión: `1.0` para `1.0.0`, `1.0.1` para una corrección, etc. No mantener números separados en el HTML.

## Cada cambio

1. Registrar la solicitud en `BITACORA.md` y revisar el estado del código antes de editar.
2. Implementar y verificar en desarrollo, usando datos ficticios para las pruebas.
3. Actualizar versión y bitácora al cerrar una entrega, con pruebas y estado real.
4. Conservar el commit y una etiqueta `vX.Y.Z` como referencia del código; no mover ni reutilizar etiquetas existentes.
5. Integrar y probar localmente cuando corresponda, preservando ajustes particulares.
6. Para producción: preparar paquete con manifiesto y SHA256, respaldo y verificación aplicables, instalar paso a paso con el usuario y registrar el resultado. No sustituir producción con una base de desarrollo.

El manifiesto de una publicación debe indicar versión, commit, ajustes particulares de la copia de publicación y hash del paquete. La etiqueta de Git identifica el código, no garantiza que el servidor tenga esa versión.

## Protección de la operación existente

Preservar configuraciones privadas, parámetros particulares de `iniciar-windows.ps1`, cuenta administrativa, mapa real de terminales, fotografías, estado de aplicación y ajustes de proxy de producción. Nunca incluir contraseñas en bitácoras o manifiestos. No borrar registros reales para probar una entrega.

No se inspecciona ni modifica el servidor por iniciativa propia. La integración y el despliegue se guían con instrucciones concretas al usuario, como se ha trabajado en esta conversación.
