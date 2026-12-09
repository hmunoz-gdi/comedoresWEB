# Publicación SICOM 1.1.2

## Entrega preparada el 9 de diciembre de 2026

La pantalla de reportes de servicios muestra únicamente **Imprimir / guardar PDF** y **Exportar resumen Excel (.xlsx)**. Se mantienen filtros, resumen, detalle en pantalla y permisos. Los manejadores anteriores permanecen para compatibilidad con consultas existentes; no aparecen como acciones adicionales.

El paquete Linux incluye las reglas de 1.1 y los avisos/cantidad propia de 1.1.1. Conserva las variantes locales de servicios, estilos, contador y selección de texto revisadas con el usuario. Las modificaciones particulares de publicación quedan registradas en el manifiesto; no se aplican al proyecto local ni se sobrescribe una configuración del usuario.

Preparación: `scripts/preparar-linux-release.py`, desde checkout limpio, Release `linux-x64`, dependiente de ASP.NET Core 10 y `UseAppHost=false`. La publicación está directamente en la raíz del TAR. Se generan SHA256, manifiesto y copia de comprobación. No incluye `appsettings*.json`, fotografías personales, `.local`, datos ni respaldos. Sí incluye las dos imágenes institucionales del inicio.

La copia de publicación procesa `X-Forwarded-For` y `X-Forwarded-Proto` antes de autenticación, exclusivamente desde el proxy `127.0.0.1` y con un salto. Mantiene HTTP sin añadir redirección a HTTPS. En el servidor se conserva la configuración privada y su enlace existente.

## Verificación realizada

- Compilación de desarrollo y publicación Release correctas.
- Prueba integral de navegador: límites, avisos, cantidades, fechas, exportaciones, perfiles y cuatro tamaños; exactamente dos acciones de reporte.
- Arranque del paquete publicado en modo **Production**, usando una base temporal propia: login por HTTP, dos acciones, XLSX legible con 19 columnas, PDF válido, imágenes visibles y versión 1.1.2.
- Resolución de IP mediante proxy de un salto y una terminal ficticia autorizada, y rechazo de una cadena que intenta sobrepasar ese salto; simulaciones ignoradas en Production.
- Archivo TAR sin rutas externas o enlaces, con todos sus archivos contrastados contra las huellas del manifiesto. Sin archivos de configuración privada.

Estas verificaciones no constituyen un despliegue ni una prueba en el servidor real.

## Instalación guiada con el usuario

1. Descargar el TAR y verificar SHA256.
2. Transferir a la carpeta de migración y verificar nuevamente SHA256 en el servidor.
3. Extraer a una carpeta nueva; comprobar DLL, archivos de runtime e imágenes.
4. Pausar el servicio, generar respaldo actualizado del código, configuración, estado, fotos y base. Verificar el respaldo de base en una restauración temporal.
5. Instalar conservando el enlace a `appsettings.Production.json` y las rutas reales de fotos/estado. No copiar bases de desarrollo ni cambiar terminales o cuentas.
6. Arrancar y comprobar servicio, HTTP, datos preservados y funciones en el navegador. No crear registros ficticios en producción.
7. Registrar las evidencias de despliegue, fecha y ubicación del respaldo. Si se revierte sólo código, conservar los datos recibidos.

**Estado actual:** paquete preparado y verificado; instalación en producción pendiente. La compilación o la descarga no cambian ese estado.

## Descarga verificada

[Paquete TAR Linux 1.1.2](https://raw.githubusercontent.com/hmunoz-gdi/comedoresWEB/094da881590668b409579d19f7be9ca7c898399f/paquetes/sicom-linux-1.1.2.tar.gz).

SHA256: `91a6bc3ec2b7d23018ecd3ff7d4440acc5112c273615eec64393b968d6fe559c`. El manifiesto y el resultado de verificación se conservan en la rama `entregas/sicom-1.1.2`, carpeta `paquetes`. La descarga pública fue contrastada con esta huella.
