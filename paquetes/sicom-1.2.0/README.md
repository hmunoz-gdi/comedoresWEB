# Entrega SICOM Web 1.2.0

Código: 185133cd6fbfab9d992eca2cfa8b4814d09f9fe9, etiqueta v1.2.0.

SHA256 del TAR: 775ecb4d557ca49da3ea8152414b16c85d07861e402c3de74a74f612c79c56c4

Linux x64, framework dependiente ASP.NET Core 10, 57 archivos. No incluye configuración privada, fotos de empleados ni bases de datos. Incluye las variantes locales revisadas, HTTP y proxy local de un salto. No ejecuta inicialización en Production. El rol RH se crea al asignarlo desde Usuarios, no al arrancar.

Pruebas de la publicación en base temporal propia: inicio de sesión Production, nuevo rol inicialmente ausente, creación desde Administración, reportes de tres comedores, filtros, Excel de dos hojas/PDF, rechazo GET/POST en módulos no autorizados, cancelación rechazada, cambio de perfil sin permisos residuales e invalidación de sesión. Revisar VERIFICACION.json para resultados y advertencia existente de dependencia.

Paquete preparado y verificado; no instalado por esta publicación. Integrar y probar primero en localhost. Para producción, usar carpeta de entrega y respaldo nuevos, mantener configuración, datos, fotos y cuentas, verificar restauración independiente y usar la instalación 1.1.3 vigente como referencia de reversión. No usar el respaldo de ayer como único respaldo de datos.
