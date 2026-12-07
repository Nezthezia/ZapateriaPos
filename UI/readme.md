# Sistema para Zapaterías (C# WinForms) — Documentación y Arquitectura

Sistema de punto de venta, control de inventario, historial de movimientos y reportes en **C# y WinForms**. Está pensado para operar de forma **gratuita en 1 sola tienda** (100% local con SQLite) y escalar a **varias tiendas mediante suscripción mensual** (con backend, base de datos SQL externa y sincronización en segundo plano).

---

## 1. Reglas de negocio y operación

* **1 tienda (gratis):** Funciona en local con SQLite sin requerir pago mensual ni conexión constante a internet.
* **Varias tiendas (suscripción mensual de paga):** Activa la sincronización y gestión multi-sucursal vinculando el `GUID` de la cuenta/instalación en una página web con pasarela de pago (Mercado Pago o Stripe).
* **SQLite primero, siempre:** Incluso en modo multi-tienda, las operaciones de la tienda se guardan primero en SQLite local para que la caja nunca se detenga si se va el internet.
* **Monolito modular sin dependencias circulares:** La interfaz de WinForms no ejecuta SQL directamente; se comunica con servicios/módulos de negocio, y estos acceden a SQLite local o al cliente de sincronización remoto.
* **Sincronización con intervalo aleatorio:** Una tarea en segundo plano envía los datos pendientes cada cierto tiempo aleatorio para evitar que todas las tiendas golpeen el servidor al mismo segundo.
* **Precios sugeridos:** Evaluar entre **$200 MXN/mes** (entrada/básico) y **$500 MXN/mes** (multi-tienda con sincronización y respaldo) según el alcance y soporte que ofrezcas.

---

## 2. Estructura de carpetas y módulos en C#

```text
ZapateriaSystem/
├── UI.WinForms/
│   ├── Forms/
│   │   ├── FrmPrincipal.cs
│   │   ├── FrmVentas.cs
│   │   ├── FrmInventario.cs
│   │   ├── FrmMovimientosStock.cs
│   │   ├── FrmReportesExcel.cs
│   │   └── FrmLicenciaMultiTienda.cs
│   └── Controls/
│       └── BarraEstadoInferior.cs      # Muestra GUID (con copiar), estado de plan y red
├── Modulos/
│   ├── Catalogo/
│   │   └── ServicioCatalogo.cs
│   ├── Inventario/
│   │   └── ServicioInventario.cs
│   ├── Ventas/
│   │   └── ServicioVentas.cs
│   ├── Reportes/
│   │   └── ServicioExportacionExcel.cs
│   └── SuscripcionSync/
│       ├── ServicioLicencia.cs
│       └── TareaSyncAleatoria.cs       # Background worker con intervalo aleatorio
├── Datos/
│   ├── Sqlite/
│   │   ├── ConexionSqlite.cs
│   │   └── RepositorioSqlite.cs
│   └── Remoto/
│       ├── ClienteApiSync.cs
│       └── DtosSincronizacion.cs
└── Entidades/
    ├── Zapato.cs
    ├── Venta.cs
    └── MovimientoStock.cs