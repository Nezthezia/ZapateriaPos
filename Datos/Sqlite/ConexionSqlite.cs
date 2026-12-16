using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Datos.Sqlite
{
    public class ConexionSqlite
    {
        private readonly string _cadenaConexion;
        private const string nombreArchivo = "zapateria_local.db";

        public ConexionSqlite()
        {
            string carpetaApp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "ZapateriaPOS");

            Directory.CreateDirectory(carpetaApp);

            string rutaDb = Path.Combine(carpetaApp, nombreArchivo);
            _cadenaConexion = $"Data Source={rutaDb}";
        }

        public SqliteConnection CrearConexionAbierta()
        {
            var conexion = new SqliteConnection(_cadenaConexion);
            conexion.Open();
            return conexion;
        }

        public void InicializarTablas()
        {
            using var conexion = CrearConexionAbierta();
            using var cmd = conexion.CreateCommand();

            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Zapatos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ZapatoGuid TEXT NOT NULL UNIQUE,
                    CodigoMarca TEXT NOT NULL,
                    CodigoBarras TEXT NOT NULL,
                    Marca TEXT NOT NULL,
                    Color TEXT NOT NULL,
                    TallaMx TEXT NOT NULL,
                    TallaEu TEXT NOT NULL,
                    TallaUe TEXT NOT NULL,
                    PrecioCompra TEXT NOT NULL,
                    PrecioVenta TEXT NOT NULL,
                    Stock INTEGER NOT NULL DEFAULT 0,
                    SyncEstado INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS Ventas (
                   Id INTEGER PRIMARY KEY AUTOINCREMENT,
                   VentaGuid TEXT NOT NULL UNIQUE,
                   CantidadTotalPares INTEGER NOT NULL,
                   PagoCliente TEXT NOT NULL DEFAULT '0',
                   CambioCliente TEXT NOT NULL DEFAULT '0',
                   MetodoPago INTEGER NOT NULL DEFAULT 1,
                   TotalVenta TEXT NOT NULL,
                   GananciaTotal TEXT NOT NULL,
                   FechaHora TEXT NOT NULL,
                   SyncEstado INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS VentaDetalles (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                VentaId INTEGER NOT NULL,
                ZapatoId INTEGER NOT NULL,
                CodigoReferencia TEXT NOT NULL,
                TallaVendida TEXT NOT NULL,
                CantidadPares INTEGER NOT NULL,
                PrecioCompraUnitario TEXT NOT NULL,
                PrecioVentaUnitario TEXT NOT NULL,
                Subtotal TEXT NOT NULL,
                Ganancia TEXT NOT NULL,
                FOREIGN KEY (VentaId) REFERENCES Ventas(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS MovimientosStock (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MovimientoGuid TEXT NOT NULL UNIQUE,
                    ZapatoId INTEGER NOT NULL,
                    TipoMovimiento INTEGER NOT NULL,
                    Cantidad INTEGER NOT NULL,
                    Motivo TEXT NOT NULL,
                    FechaHora TEXT NOT NULL,
                    SyncEstado INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS LicenciaLocal (
                    Id INTEGER PRIMARY KEY CHECK (Id = 1),
                    CuentaGuid TEXT NOT NULL,
                    EstadoPago TEXT NOT NULL DEFAULT 'Inactivo',
                    FechaVencimiento TEXT NULL,
                    ActualizadoEn TEXT NOT NULL
                );
            ";

            cmd.ExecuteNonQuery();
        }
    }
}
