# Clínica Odontológica

Aplicación WinForms para .NET 10 con persistencia en SQL Server y capas `Models`, `Services`, `Repositories` y `UI`.

## Puesta en marcha

1. Ejecuta `Database\ClinicaOdontologica.sql` en SQL Server Management Studio. El script crea la base `ClinicaOdontologica` y datos de ejemplo.
2. Ajusta `CadenaConexion` en `appsettings.json` si el servidor SQL no está en `localhost` o no usas autenticación integrada.
3. Abre `ProyectoFinal.slnx` en Visual Studio 2026 y ejecuta el proyecto.

Las citas ocupan 60 minutos por defecto. La validación no considera las citas canceladas y rechaza horarios que se traslapen para el mismo técnico.

## Importación de servicios

El CSV debe usar UTF-8, encabezado y columnas separadas por coma con punto decimal:

```csv
Id,Nombre,PrecioBase
1,Consulta general,550.00
2,"Limpieza, profunda",800.00
```

Si el `Id` ya existe solo se actualiza `PrecioBase`; si no, se inserta el registro. La importación completa se confirma en una transacción.
