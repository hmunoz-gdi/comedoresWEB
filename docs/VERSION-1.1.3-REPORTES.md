# SICOM 1.1.3 — formato de reportes

El botón **Exportar resumen Excel (.xlsx)** produce un libro con dos hojas:

- **Resumen**: periodo seleccionado, Comedor, Registros, Desayunos, Comidas, Cenas, Adicionales, Para llevar y TOTAL GENERAL.
- **Detalle**: una fila por empleado/fecha/comedor/turno/responsable, cantidades y horarios separados; incluye las columnas de primera y segunda cena y fecha/hora real de captura.

Registros es el número de filas agrupadas de Detalle, no el total de servicios. Adicionales conserva la clasificación existente (`DailySequence > 1`); adicionales y para llevar ya están incluidos en las cantidades por tipo. No sumar esas columnas nuevamente. Los cancelados no forman parte del reporte. Los filtros y permisos de comedor siguen aplicándose antes de generar el archivo.

Los encabezados de entrega usan la terminología actual, aunque la referencia visual enviada tenía vocabulario anterior. Las horas múltiples y excesos históricos se conservan; no se corrigen datos automáticamente.

La pantalla imprimible/PDF muestra el resumen por comedor seguido del detalle. Se mantienen únicamente los dos botones de salida existentes.

## Verificación

`dotnet run --project tests/Comedores.ReportChecks`

Prueba sin base de datos, con consumos ficticios. Genera `/tmp/SICOM-ejemplo-reportes-1.1.3.xlsx` por defecto; puede recibir otra ruta como argumento. Cubre totales, agrupación, cancelaciones, captura retroactiva, cenas históricas, ceros iniciales, texto literal, filtros y resultados vacíos.

## Integración local

Comparar e integrar solamente ReportExcel.cs, el nuevo ReportWorkbook.cs, Pages/Reports.cshtml y Pages/Reports.cshtml.cs, además de actualizar Version del proyecto a 1.1.3 y registrar la bitácora. Respaldar antes. Preservar los cambios de arranque de Windows en Program.cs y scripts/iniciar-windows.ps1, y toda configuración privada. No reemplazar el proyecto completo ni copiar configuración desde desarrollo.

El paquete Linux 1.1.2 no contiene estos cambios. Esta documentación no acredita instalación en Windows ni en producción.
