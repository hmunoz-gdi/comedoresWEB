# SICOM 1.2.0 — Recursos Humanos

Perfil `RecursosHumanos`, mostrado como **Recursos Humanos · Sólo reportes de los tres comedores**. Administración puede crear una cuenta individual o cambiar el perfil de una cuenta no administrativa desde Usuarios y perfiles. No usar la cuenta administrativa para RH. Cada persona debe tener su propia cuenta y contraseña.

Puede consultar reportes globales o por comedor, fecha, categoría y empleado; imprimir/PDF y exportar el libro de Resumen y Detalle. No tiene permisos de captura, entrega, cancelación, catálogo, usuarios, auditoría ni comentarios. Los controles se aplican en las políticas del servidor y en cada cancelación; ocultar botones no es la protección principal.

No se requiere comedor asignado ni una terminal de captura para RH. El acceso se hace por la red que permite llegar al servidor; no se modifica red, firewall ni SSH. Se conserva la restricción de terminal para Operación.

## Datos y arranque

No cambia el esquema. Si el rol no existe en Identity, se crea dentro de la transacción al asignarlo desde Administración. No se crea ninguna cuenta RH ni contraseña automáticamente. El cambio de perfil retira roles y comedor anteriores e invalida la sesión. Se conserva la auditoría de consultas y exportaciones y de cambios administrativos.

Producción no ejecuta inicialización automática de esquema, roles o datos. En desarrollo puede omitirse con `Database:SkipInitialization=true`. Preservar los ajustes privados de Program.cs y el script de arranque de Windows que ya fueron adaptados en el equipo del usuario.

## Integración local

`scripts/actualizar-v1.2.0-windows.ps1` integra selectivamente AccessProfiles, Users y ReportsModel con huellas conocidas de 1.1.3, añade RH a la política Reports sin reemplazar Program.cs completo, actualiza únicamente Version y agrega bitácora local. Respalda antes y se detiene ante archivos desconocidos. No toca conexiones, scripts de arranque ni base de datos. Cerrar la instancia local antes de compilar; usar el comando de arranque local ya validado, con inicialización omitida.

## Publicación

Usar una carpeta de entrega nueva para 1.2.0. Conservar la versión 1.1.3 instalada y su recuperación como reversión; no reutilizar rutas de trabajo ni el respaldo del día anterior como único respaldo. Preparar transferencia y verificaciones mientras el servicio sigue activo. Pausar captura sólo para detener, respaldar, comprobar la restauración, instalar y verificar.

Mantener `/etc/comedores`, el enlace de configuración privada, `/var/lib/comedores`, fotos, IP reales, propietarios y permisos. PostgreSQL de producción: 17, puerto 5433, base comedores. No importar bases locales ni ejecutar inicialización. El paquete y su SHA256 no acreditan instalación: registrar evidencia de cada paso.

## Descargas verificadas

- [Parche local selectivo](https://raw.githubusercontent.com/hmunoz-gdi/comedoresWEB/185133cd6fbfab9d992eca2cfa8b4814d09f9fe9/scripts/actualizar-v1.2.0-windows.ps1)
- [Paquete Linux 1.2.0](https://raw.githubusercontent.com/hmunoz-gdi/comedoresWEB/c73373458a7c25f832a4e96fe4a7f6ac0603b3e9/paquetes/sicom-1.2.0/sicom-linux-1.2.0.tar.gz)
- SHA256 TAR: `775ecb4d557ca49da3ea8152414b16c85d07861e402c3de74a74f612c79c56c4`.
- [Manifiesto y verificación](https://github.com/hmunoz-gdi/comedoresWEB/tree/c73373458a7c25f832a4e96fe4a7f6ac0603b3e9/paquetes/sicom-1.2.0).

La publicación conserva una advertencia NU1902 de Identity sobre procesamiento de passkeys. SICOM utiliza contraseña y no expone un flujo de passkeys. No se cambia ni se declara actualizada la plataforma .NET del servidor en esta entrega.
