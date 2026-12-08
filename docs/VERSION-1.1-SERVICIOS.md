# SICOM Web 1.1 — servicios, entregas y fechas pasadas

Solicitud del 8 de diciembre de 2026. Referencia anterior conservada: `v1.0.0`. Esta guía reemplaza las indicaciones anteriores que permitían repetir desayuno o comida con una confirmación.

## Límites diarios

Cada empleado puede tener, sumando **todos los comedores**, como máximo:

| Servicio | Máximo por fecha |
|---|---:|
| Desayuno (DYN) | 1 |
| Comida (COM) | 1 |
| Cena (CEN) | 2 |
| Total | 4 |

Aplica también a turno especial, Coordinación y registros retroactivos. Una confirmación no evita el límite. La segunda cena individual, o la segunda cena recibida en otra entrega, conserva el aviso de confirmación; se bloquea la tercera.

Los registros individuales y los grupos utilizan el mismo bloqueo por empleado. Si dos equipos intentan utilizar el último cupo simultáneamente, no se guardan ambos. Se cuentan consumos vigentes: las cancelaciones liberan cupo, pero no borran filas ni permiten reutilizar una solicitud cancelada. El consecutivo diario sigue siendo único y no se renumera; por eso puede superar cuatro después de cancelaciones aunque haya como máximo cuatro servicios vigentes.

No se modifican automáticamente datos anteriores. Si un histórico excede los nuevos máximos, se conserva completo; se bloquean nuevas capturas que excedan el cupo de esa fecha.

## Entrega para compañeros

La pantalla y los reportes utilizan **Entrega para compañeros**, **Responsable de entrega** y **Folio de entrega**. Los nombres internos de tablas y rutas permanecen para conservar compatibilidad e historial; los eventos de auditoría antiguos no se reescriben.

- Identificar al responsable y agregar los compañeros.
- Elegir si se incluye servicio propio.
- En cena, elegir **Una cena propia** o **Dos cenas propias**.
- Cada compañero recibe **una cena por entrega**, según la confirmación del usuario. Puede recibir la segunda en otra entrega o registro individual, respetando el máximo diario.
- Dos cenas propias más un compañero equivalen a **tres servicios**. Las dos propias no se marcan como encargos; la del compañero sí.
- Si alguno agota su cupo, se rechaza el grupo completo; no se guardan integrantes parcialmente.

El grupo conserva idempotencia: reintentar el mismo folio no duplica servicios; cambiar su fecha, cantidad o integrantes no reutiliza el folio. También se reconocen folios del formato anterior. Tras una respuesta de red incierta se conserva el envío original y se bloquea su edición hasta conocer el resultado.

## Fecha de servicio para Coordinación

En registro individual y entregas, Coordinación elige **hoy o una fecha pasada**. No se permiten fechas futuras. El formulario conserva la fecha después de guardar y la muestra como contexto; los conteos y límites corresponden a esa fecha. Operación no tiene ese selector y el servidor rechaza fechas enviadas por ese perfil; conserva fecha y horario del servidor.

La **fecha del servicio** y la **fecha/hora de captura** se distinguen:

- `ServiceDate` identifica el día al que corresponde el servicio.
- `OccurredAt` conserva el momento de captura del servidor (o la hora de prueba explícita sólo en desarrollo).
- La auditoría mantiene su hora real e identifica la fecha del servicio retroactivo.

No se reconstruye una hora histórica que el coordinador no proporcionó. Las horas de las cenas en reportes son horas de captura. Para consultar retroactivos se debe elegir el periodo de la fecha del servicio, no el de captura.

## Excel y columnas

Los botones **Exportar resumen Excel (.xlsx)** y **Exportar detalle Excel (.xlsx)** generan libros nativos: columnas separadas, encabezados inmovilizados y autofiltro. Los números de empleado son texto para conservar ceros iniciales; los conteos son numéricos. Los textos que comienzan con signos de fórmula se guardan como texto literal.

Se conserva el CSV, ahora con BOM UTF-8 y directiva `sep=;` para Excel. Los consumidores que procesen ese archivo deben omitir la primera línea de separador antes de interpretar la cabecera.

El resumen y el grid distinguen **Cena 1** y **Cena 2**, conservando cantidades y todas las horas históricas. La agrupación sigue siendo por empleado, fecha, comedor y contexto de responsable; la regla del máximo, en cambio, suma todos los comedores. La exportación incluye fecha/hora de captura para distinguir registros retroactivos. Los filtros y permisos del reporte se aplican también al XLSX.

## Integración

No requiere columnas nuevas ni paquetes adicionales. Cambian validaciones, pantallas, auditoría y exportaciones. Integrar todos los archivos de la entrega juntos. Preservar cuentas, configuraciones privadas, fotos, parámetros del arranque y ajustes particulares de publicación, incluidos ForwardedHeaders y la corrección de imágenes local.

Primero integrar y validar en desarrollo local. La producción se actualiza paso a paso con el usuario, mediante respaldo y publicación verificada; no se copia una base de desarrollo sobre producción. Revertir código no elimina históricos ni renumera servicios.

## Verificación

- Compilación sin errores ni advertencias.
- 185 comprobaciones .NET, todas en bases temporales: límites, concurrencia, idempotencia y formato anterior, fechas pasadas/futuras, cancelaciones, grupos, reportes y módulos existentes.
- `tests/browser/service-rules.cjs`: instancia y base propias, prueba integral de Operación y Coordinación, fecha retroactiva, dos propias más un compañero, límites, contador, exportaciones y cuatro tamaños de pantalla.
- Regresión de `tests/browser/feedback.cjs`: captura, consulta, privacidad, perfiles, CSV, atención y reinicio del módulo de comentarios sin fallos.
- Archivos XLSX abiertos con un lector independiente, verificando columnas, filas, tipos de celda, filtros y ceros iniciales.
- Los scripts históricos que suponen repeticiones ilimitadas ya no representan la regla vigente; para esta entrega utilizar la suite .NET y la prueba integral anterior.

Las imágenes usan datos ficticios.

![Entrega de dos cenas propias y una de compañero](capturas/1.1/entrega-cenas.png)

![Selección de fecha pasada para Coordinación](capturas/1.1/fecha-servicio.png)

![Reportes y exportación a Excel](capturas/1.1/reportes.png)
