# SICOM 1.1.1 — aviso de máximo y cantidad propia visible

Corrección solicitada el 8 de diciembre de 2026, sobre la versión 1.1 ya integrada y compilada localmente por el usuario.

## Advertencia

Al intentar exceder el máximo de un desayuno, una comida o dos cenas por empleado y fecha, sumando todos los comedores, aparece una ventana de texto **Máximo de servicios alcanzado** con un único botón **Aceptar**. No se ofrece continuar ni se guarda un servicio adicional. Si un integrante de una entrega agota el cupo, se advierte y el grupo completo sigue sin guardarse. El grupo se conserva para corregirlo; no se borra ni se confirma automáticamente.

El permiso de registrar la segunda cena y sus confirmaciones habituales permanecen: el máximo es dos; el aviso de esta corrección corresponde al intento que lo excede. La fecha pasada de Coordinación se sigue respetando al evaluar los cupos.

## Responsable

Al identificar al responsable, con **Incluir servicio propio** seleccionado, aparece el selector **Cantidad de servicios propios**:

- **1 servicio propio**, disponible en desayuno, comida o cena según el horario o selección autorizada.
- **2 cenas propias**, habilitada sólo en cena.

En desayuno y comida la segunda opción se muestra deshabilitada y un texto explica la restricción. Así la opción es visible sin permitir duplicar un desayuno o una comida. Si el responsable ya tiene una cena en esa fecha, pedir dos más se bloquea: debe elegir una para respetar el máximo de dos. Cada compañero mantiene un servicio por entrega y como máximo dos cenas por fecha.

## Integración sin reemplazar carpetas

`scripts/actualizar-v1.1.1-windows.ps1` aplica exclusivamente esta corrección sobre 1.1.0 o 1.1.1. Incluye las variantes de los estilos y servicios previamente revisadas con el usuario. Rechaza modificaciones desconocidas antes de escribir, conserva `Program.cs` y la configuración del proyecto salvo `<Version>`, crea un respaldo de los archivos afectados y revierte ante fallos. Actualiza dos pruebas de la entrega y añade una entrada a la bitácora local. No requiere volver a descargar ni modificar el ZIP original 1.1.0.

Detener la instancia local con Ctrl+C. Ejecutar desde PowerShell, con rutas explícitas:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\actualizar-v1.1.1-windows.ps1 -Proyecto 'C:\ruta\proyecto-actual' -Respaldos 'C:\Proyectos\Respaldos-Comedores'
```

El script de esta corrección se descarga por separado del repositorio. Se puede añadir `-SoloRevisar`. Después compilar el proyecto y revisar el resultado antes de arrancar. No necesita cambios de esquema ni paquetes nuevos; no ejecuta SQL ni inicia la aplicación.

## Verificación

187 comprobaciones .NET y prueba integral de navegador, verificadas tanto en la versión común como en la copia fusionada con los ajustes locales: máximo bloqueado sin opción de continuar; aceptación del diálogo no guarda; selector visible y opción doble restringida a cena; fechas, perfiles, exportaciones y cuatro tamaños. Parche verificado sobre copias normales y con ajustes locales: revisión sin escritura, conservación del resto de archivos, idempotencia, rechazo de conflictos y rollback.

No se declara instalada en Windows ni producción hasta recibir el resultado del usuario.

![Aviso con un solo botón, usando datos ficticios](capturas/1.1.1/aviso-maximo.png)
