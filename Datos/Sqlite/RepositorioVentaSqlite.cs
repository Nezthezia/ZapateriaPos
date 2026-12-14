using System;
using System.Collections.Generic;
using System.Globalization;
using Entidades;
using Microsoft.Data.Sqlite;

namespace Datos.Sqlite
{
    public class RepositorioVentaSqlite
    {
        private readonly ConexionSqlite _conexion;

        public RepositorioVentaSqlite(ConexionSqlite conexion)
        {
            _conexion = conexion;
        }

        public void RegistrarVenta(Venta venta)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var tx = conn.BeginTransaction();
            try
            {
                long ventaId;

                // 1. Insertar cabecera de venta
                using (var cmdVenta = conn.CreateCommand())
                {
                    cmdVenta.Transaction = tx;
                    cmdVenta.CommandText = @"
                INSERT INTO Ventas
                    (VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado)
                VALUES
                    (@Guid, @CantidadTotalPares, @PagoCliente, @CambioCliente, @MetodoPago, @TotalVenta, @GananciaTotal, @FechaHora, @SyncEstado);
                SELECT last_insert_rowid();";

                    cmdVenta.Parameters.AddWithValue("@Guid", venta.VentaGuid.ToString());
                    cmdVenta.Parameters.AddWithValue("@CantidadTotalPares", venta.CantidadTotalPares);
                    cmdVenta.Parameters.AddWithValue("@PagoCliente", venta.PagoCliente.ToString(CultureInfo.InvariantCulture));
                    cmdVenta.Parameters.AddWithValue("@CambioCliente", venta.CambioCliente.ToString(CultureInfo.InvariantCulture));
                    cmdVenta.Parameters.AddWithValue("@MetodoPago", (int)venta.MetodoPago);
                    cmdVenta.Parameters.AddWithValue("@TotalVenta", venta.TotalVenta.ToString(CultureInfo.InvariantCulture));
                    cmdVenta.Parameters.AddWithValue("@GananciaTotal", venta.GananciaTotal.ToString(CultureInfo.InvariantCulture));
                    cmdVenta.Parameters.AddWithValue("@FechaHora", venta.FechaHora.ToString("o", CultureInfo.InvariantCulture));
                    cmdVenta.Parameters.AddWithValue("@SyncEstado", (int)venta.SyncEstado);

                    ventaId = (long)(cmdVenta.ExecuteScalar() ?? 0L);
                }

                // 2. Insertar cada zapato vendido en VentaDetalles
                foreach (var detalle in venta.Detalles)
                {
                    using var cmdDet = conn.CreateCommand();
                    cmdDet.Transaction = tx;
                    cmdDet.CommandText = @"
                INSERT INTO VentaDetalles
                    (VentaId, ZapatoId, CodigoReferencia, TallaVendida, CantidadPares,
                     PrecioCompraUnitario, PrecioVentaUnitario, Subtotal, Ganancia)
                VALUES
                    (@VentaId, @ZapatoId, @CodigoReferencia, @TallaVendida, @CantidadPares,
                     @PrecioCompraUnitario, @PrecioVentaUnitario, @Subtotal, @Ganancia);";

                    cmdDet.Parameters.AddWithValue("@VentaId", ventaId);
                    cmdDet.Parameters.AddWithValue("@ZapatoId", detalle.ZapatoId);
                    cmdDet.Parameters.AddWithValue("@CodigoReferencia", detalle.CodigoReferencia);
                    cmdDet.Parameters.AddWithValue("@TallaVendida", detalle.TallaVendida);
                    cmdDet.Parameters.AddWithValue("@CantidadPares", detalle.CantidadPares);
                    cmdDet.Parameters.AddWithValue("@PrecioCompraUnitario", detalle.PrecioCompraUnitario.ToString(CultureInfo.InvariantCulture));
                    cmdDet.Parameters.AddWithValue("@PrecioVentaUnitario", detalle.PrecioVentaUnitario.ToString(CultureInfo.InvariantCulture));
                    cmdDet.Parameters.AddWithValue("@Subtotal", detalle.Subtotal.ToString(CultureInfo.InvariantCulture));
                    cmdDet.Parameters.AddWithValue("@Ganancia", detalle.Ganancia.ToString(CultureInfo.InvariantCulture));

                    cmdDet.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<Venta> ObtenerVentasPorDia(DateTime fecha)
        {
            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE DATE(FechaHora) = DATE(@Fecha)
                ORDER BY FechaHora DESC";
            cmd.Parameters.AddWithValue("@Fecha", fecha.ToString("yyyy-MM-dd"));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ventas.Add(MapearVenta(reader));
            }

            foreach (var venta in ventas)
            {
                venta.Detalles = ObtenerDetallesPorVentaId(conn, venta.Id);
            }

            return ventas;
        }

        public List<Venta> ObtenerVentasPorRango(DateTime inicio, DateTime fin)
        {
            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE DATE(FechaHora) >= DATE(@Inicio) AND DATE(FechaHora) <= DATE(@Fin)
                ORDER BY FechaHora ASC";
            cmd.Parameters.AddWithValue("@Inicio", inicio.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@Fin", fin.ToString("yyyy-MM-dd"));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ventas.Add(MapearVenta(reader));
            }

            foreach (var venta in ventas)
            {
                venta.Detalles = ObtenerDetallesPorVentaId(conn, venta.Id);
            }

            return ventas;
        }

        public List<Venta> ObtenerVentasPendientesSync()
        {
            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE SyncEstado = @Pendiente
                ORDER BY FechaHora ASC";
            cmd.Parameters.AddWithValue("@Pendiente", (int)SyncEstado.Pendiente);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ventas.Add(MapearVenta(reader));
            }

            foreach (var venta in ventas)
            {
                venta.Detalles = ObtenerDetallesPorVentaId(conn, venta.Id);
            }

            return ventas;
        }

        public void ActualizarSyncEstado(int ventaId, SyncEstado nuevoEstado)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Ventas
                SET SyncEstado = @NuevoEstado
                WHERE Id = @VentaId";
            cmd.Parameters.AddWithValue("@NuevoEstado", (int)nuevoEstado);
            cmd.Parameters.AddWithValue("@VentaId", ventaId);
            cmd.ExecuteNonQuery();
        }

        private static List<VentaDetalle> ObtenerDetallesPorVentaId(SqliteConnection conn, int ventaId)
        {
            var detalles = new List<VentaDetalle>();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaId, ZapatoId, CodigoReferencia, TallaVendida, CantidadPares,
                       PrecioCompraUnitario, PrecioVentaUnitario, Subtotal, Ganancia
                FROM VentaDetalles
                WHERE VentaId = @VentaId";
            cmd.Parameters.AddWithValue("@VentaId", ventaId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                detalles.Add(new VentaDetalle
                {
                    Id = reader.GetInt32(0),
                    VentaId = reader.GetInt32(1),
                    ZapatoId = reader.GetInt32(2),
                    CodigoReferencia = reader.GetString(3),
                    TallaVendida = reader.GetString(4),
                    CantidadPares = reader.GetInt32(5),
                    PrecioCompraUnitario = decimal.Parse(reader.GetString(6), CultureInfo.InvariantCulture),
                    PrecioVentaUnitario = decimal.Parse(reader.GetString(7), CultureInfo.InvariantCulture),
                    Subtotal = decimal.Parse(reader.GetString(8), CultureInfo.InvariantCulture),
                    Ganancia = decimal.Parse(reader.GetString(9), CultureInfo.InvariantCulture)
                });
            }

            return detalles;
        }

        public Venta? ObtenerVentaPorGuid(Guid ventaGuid)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE VentaGuid = @VentaGuid";
            cmd.Parameters.AddWithValue("@VentaGuid", ventaGuid.ToString());
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var venta = MapearVenta(reader);
                venta.Detalles = ObtenerDetallesPorVentaId(conn, venta.Id);
                return venta;
            }
            return null;
        }
        private static Venta MapearVenta(SqliteDataReader reader)
        {
            return new Venta
            {
                Id = reader.GetInt32(0),
                VentaGuid = Guid.Parse(reader.GetString(1)),
                CantidadTotalPares = reader.GetInt32(2),
                PagoCliente = decimal.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                CambioCliente = decimal.Parse(reader.GetString(4), CultureInfo.InvariantCulture),
                MetodoPago = (MetodoPago)reader.GetInt32(5),
                TotalVenta = decimal.Parse(reader.GetString(6), CultureInfo.InvariantCulture),
                GananciaTotal = decimal.Parse(reader.GetString(7), CultureInfo.InvariantCulture),
                FechaHora = DateTime.Parse(reader.GetString(8), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                SyncEstado = (SyncEstado)reader.GetInt32(9)
            };
        }
    
    }
}