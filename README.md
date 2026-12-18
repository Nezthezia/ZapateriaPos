# ZapateriaPOS

Aplicación de escritorio para administrar una zapatería: catálogo e inventario de calzado, ventas, movimientos de existencias y componentes para reportes y operaciones multi-tienda.

## Requisitos

- Windows, por el uso de Windows Forms.
- .NET 10 SDK.
- Visual Studio 2026 o una terminal con el SDK de .NET 10.

## Ejecutar

Desde la carpeta raíz del repositorio:

```powershell
dotnet restore .\ZapateriaPos.slnx
dotnet build .\ZapateriaPos.slnx
dotnet run --project .\UI\UI.csproj
```

También se puede abrir `ZapateriaPos.slnx` en Visual Studio y ejecutar el proyecto `UI`.

## Estructura de la solución

La solución está compuesta por cuatro proyectos:

- **`UI`**: aplicación Windows Forms, formularios y navegación principal.
- **`Modulos`**: servicios de catálogo, inventario, ventas, exportación y almacenamiento local.
- **`Datos`**: acceso a SQLite y DTO/cliente para comunicación remota.
- **`Entidades`**: modelos y enumeraciones compartidos.

Dependencias principales: `Microsoft.Data.Sqlite` para persistencia, `SQLitePCLRaw` para el motor SQLite y `ClosedXML` para generar libros de Excel.

## Funcionalidades

### Ventas

- Buscar calzado por código de barras y agregarlo al carrito.
- Cobrar en efectivo o tarjeta; el pago en efectivo valida el monto recibido y calcula el cambio.
- Registrar el detalle de la venta, total, ganancia, forma de pago y fecha/hora.
- Consultar las ventas del día y ver un resumen de efectivo, tarjeta y ganancia.
- Las consultas diarias y por rango usan fechas locales y límites de día para incluir las ventas correspondientes al calendario local.

### Catálogo e inventario

- Registrar, buscar, editar y eliminar calzado.
- Guardar código de marca, código de barras, marca, color, tallas MX/EU/US, precios y existencias.
- Los códigos de marca se normalizan a mayúsculas y aceptan letras `A-Z`, dígitos `0-9`, guion (`-`) y diagonal (`/`).
- Los códigos de barras se recortan y validan como 12 o 13 dígitos.
- Las tallas admiten dígitos y, opcionalmente, un punto o guion entre dígitos.
- Registrar movimientos de stock de tipo entrada, salida, ajuste o traspaso. El movimiento y el cambio de existencias se guardan juntos en SQLite.
- Consultar el historial de movimientos con filtro por tipo y paginación.

### Reportes y multi-tienda

- `ServicioExportacionExcel` puede generar un libro con hojas de detalle de ventas y resumen por ticket a partir de ventas que recibe.
- La pantalla de reportes todavía muestra mensajes de preparación: no está conectada actualmente a las consultas ni a la exportación.
- La pantalla de licencia/multi-tienda es una interfaz preliminar. El cliente HTTP y los DTO de sincronización están presentes, pero el flujo de sincronización y la verificación de licencia no están conectados a la aplicación principal.

## Persistencia local

La aplicación crea e inicializa la base de datos SQLite al iniciar. En Windows, el archivo se guarda en:

```text
%LOCALAPPDATA%\ZapateriaPOS\zapateria_local.db
```

Las tablas principales son:

- `Zapatos`: catálogo, precios, existencias y estado de sincronización.
- `Ventas`: encabezado de venta, pago, forma de pago, fecha y estado de sincronización.
- `VentaDetalles`: artículos y cantidades incluidos en cada venta.
- `MovimientosStock`: historial de ajustes y cambios de inventario.
- `LicenciaLocal`: estructura local para información de licencia.

El identificador local de cuenta se conserva cifrado en un archivo bajo `%LOCALAPPDATA%\ZapateriaPos\Cache\localCache.dat`.

## Flujo de inicio

`UI/Program.cs` inicializa SQLite, construye los repositorios y servicios y los entrega a los formularios. `FrmPrincipal` proporciona navegación entre ventas, inventario, movimientos, reportes y licencia.

## Notas

- La aplicación funciona principalmente con la base SQLite local; las clases remotas existentes no implican que la sincronización esté activa.
- No hay un proyecto de pruebas automatizadas incluido actualmente en la solución.