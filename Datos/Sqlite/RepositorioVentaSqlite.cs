using System;
using System.Collections.Generic;
using System.Globalization;
using Entidades;
using Microsoft.Data.Sqlite;

namespace Datos.Sqlite
{
    public class RepositorioVentaSqlite
    {
        private const string FormatoFechaLocal = "yyyy-MM-ddTHH:mm:ss";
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
                DateTime fechaLocal = NormalizarFechaLocal(venta.FechaHora);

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
                    cmdVenta.Parameters.AddWithValue("@FechaHora", fechaLocal.ToString(FormatoFechaLocal, CultureInfo.InvariantCulture));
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
            DateTime diaLocal = NormalizarFechaLocal(fecha).Date;
            string inicioDia = diaLocal.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            string inicioDiaSiguiente = diaLocal.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE FechaHora >= @Inicio AND FechaHora < @InicioDiaSiguiente
                ORDER BY FechaHora DESC, Id DESC";
            cmd.Parameters.AddWithValue("@Inicio", inicioDia);
            cmd.Parameters.AddWithValue("@InicioDiaSiguiente", inicioDiaSiguiente);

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
            DateTime inicioLocal = NormalizarFechaLocal(inicio).Date;
            DateTime finLocal = NormalizarFechaLocal(fin).Date;
            string inicioStr = inicioLocal.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            string inicioDiaSiguiente = finLocal.AddDays(1).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);

            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, CantidadTotalPares, PagoCliente, CambioCliente, MetodoPago, TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE FechaHora >= @Inicio AND FechaHora < @InicioDiaSiguiente
                ORDER BY FechaHora ASC, Id ASC";
            cmd.Parameters.AddWithValue("@Inicio", inicioStr);
            cmd.Parameters.AddWithValue("@InicioDiaSiguiente", inicioDiaSiguiente);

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
                ORDER BY FechaHora ASC, Id ASC";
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
                    PrecioCompraUnitario = LeerDecimal(reader, 6),
                    PrecioVentaUnitario = LeerDecimal(reader, 7),
                    Subtotal = LeerDecimal(reader, 8),
                    Ganancia = LeerDecimal(reader, 9)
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
                PagoCliente = LeerDecimal(reader, 3),
                CambioCliente = LeerDecimal(reader, 4),
                MetodoPago = (MetodoPago)reader.GetInt32(5),
                TotalVenta = LeerDecimal(reader, 6),
                GananciaTotal = LeerDecimal(reader, 7),
                FechaHora = ParsearFechaLocal(reader.GetString(8)),
                SyncEstado = (SyncEstado)reader.GetInt32(9)
            };
        }

        private static DateTime NormalizarFechaLocal(DateTime fecha)
        {
            if (fecha == default)
                return DateTime.Now;

            return fecha.Kind switch
            {
                DateTimeKind.Utc => fecha.ToLocalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(fecha, DateTimeKind.Local),
                _ => fecha
            };
        }

        private static DateTime ParsearFechaLocal(string valor)
        {
            if (DateTime.TryParse(valor, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime parsed))
            {
                return NormalizarFechaLocal(parsed);
            }

            return DateTime.Parse(valor, CultureInfo.InvariantCulture);
        }

        private static decimal LeerDecimal(SqliteDataReader reader, int ordinal)
        {
            if (reader.IsDBNull(ordinal))
                return 0m;

            string raw = Convert.ToString(reader.GetValue(ordinal), CultureInfo.InvariantCulture) ?? "0";
            return decimal.Parse(raw, CultureInfo.InvariantCulture);
        }
    }
}