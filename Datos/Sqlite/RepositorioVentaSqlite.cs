using System;
using System.Collections.Generic;
using System.Text;
using Entidades;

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
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO Ventas
                            (VentaGuid, ZapatoId, CodigoReferencia, TallaVendida, 
                            CantidadPares, PrecioCompraUnitario,  PrecioVentaUnitario, TotalVenta, 
                            GananciaTotal, FechaHora, SyncEstado)
                        VALUES
                            (@Guid, @ZapatoId, @CodigoReferencia, @TallaVendida, @CantidadPares, 
                            @PrecioCompraUnitario, @PrecioVentaUnitario, @TotalVenta, @GananciaTotal, 
                            @FechaHora, @SyncEstado)";
                    cmd.Parameters.AddWithValue("@Guid", venta.VentaGuid.ToString());
                    cmd.Parameters.AddWithValue("@ZapatoId", venta.ZapatoId);
                    cmd.Parameters.AddWithValue("@CodigoReferencia", venta.CodigoReferencia);
                    cmd.Parameters.AddWithValue("@TallaVendida", venta.TallaVendida);
                    cmd.Parameters.AddWithValue("@CantidadPares", venta.CantidadPares);
                    cmd.Parameters.AddWithValue("@PrecioCompraUnitario", venta.PrecioCompraUnitario);
                    cmd.Parameters.AddWithValue("@PrecioVentaUnitario", venta.PrecioVentaUnitario);
                    cmd.Parameters.AddWithValue("@TotalVenta", venta.TotalVenta);
                    cmd.Parameters.AddWithValue("@GananciaTotal", venta.GananciaTotal);
                    cmd.Parameters.AddWithValue("@FechaHora", venta.FechaHora.ToString("o", System.Globalization.CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@SyncEstado", (int)venta.SyncEstado);
                    cmd.ExecuteNonQuery();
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
                SELECT Id, VentaGuid, ZapatoId, CodigoReferencia, TallaVendida, 
                       CantidadPares, PrecioCompraUnitario, PrecioVentaUnitario, 
                       TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE DATE(FechaHora) = DATE(@Fecha)";
            cmd.Parameters.AddWithValue("@Fecha", fecha.ToString("yyyy-MM-dd"));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var venta = new Venta
                {
                    Id = reader.GetInt32(0),
                    VentaGuid = Guid.Parse(reader.GetString(1)),
                    ZapatoId = reader.GetInt32(2),
                    CodigoReferencia = reader.GetString(3),
                    TallaVendida = reader.GetString(4),
                    CantidadPares = reader.GetInt32(5),
                    PrecioCompraUnitario = reader.GetDecimal(6),
                    PrecioVentaUnitario = reader.GetDecimal(7),
                    TotalVenta = reader.GetDecimal(8),
                    GananciaTotal = reader.GetDecimal(9),
                    FechaHora = DateTime.Parse(reader.GetString(10)),
                    SyncEstado = (SyncEstado)reader.GetInt32(11)
                };
                ventas.Add(venta);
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

        public List<Venta> ObtenerVentasPorRango(DateTime InicioMes, DateTime FinMes)
        {
            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, ZapatoId, CodigoReferencia, TallaVendida, 
                       CantidadPares, PrecioCompraUnitario, PrecioVentaUnitario, 
                       TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE DATE(FechaHora) >= DATE(@InicioMes) AND DATE(FechaHora) <= DATE(@FinMes)";
            cmd.Parameters.AddWithValue("@InicioMes", InicioMes.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@FinMes", FinMes.ToString("yyyy-MM-dd"));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var venta = new Venta
                {
                    Id = reader.GetInt32(0),
                    VentaGuid = Guid.Parse(reader.GetString(1)),
                    ZapatoId = reader.GetInt32(2),
                    CodigoReferencia = reader.GetString(3),
                    TallaVendida = reader.GetString(4),
                    CantidadPares = reader.GetInt32(5),
                    PrecioCompraUnitario = reader.GetDecimal(6),
                    PrecioVentaUnitario = reader.GetDecimal(7),
                    TotalVenta = reader.GetDecimal(8),
                    GananciaTotal = reader.GetDecimal(9),
                    FechaHora = DateTime.Parse(reader.GetString(10)),
                    SyncEstado = (SyncEstado)reader.GetInt32(11)
                };
                ventas.Add(venta);
            }
            return ventas;
        }

        public List<Venta> ObtenerVentasPendientesSync()
        {
            var ventas = new List<Venta>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, ZapatoId, CodigoReferencia, TallaVendida,
                       CantidadPares, PrecioCompraUnitario, PrecioVentaUnitario,
                       TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE SyncEstado = @Pendiente
                ORDER BY FechaHora ASC";
            cmd.Parameters.AddWithValue("@Pendiente", (int)SyncEstado.Pendiente);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ventas.Add(MapearVenta(reader));
            }

            return ventas;
        }

        public Venta? ObtenerVentaPorGuid(Guid ventaGuid)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, VentaGuid, ZapatoId, CodigoReferencia, TallaVendida,
                       CantidadPares, PrecioCompraUnitario, PrecioVentaUnitario,
                       TotalVenta, GananciaTotal, FechaHora, SyncEstado
                FROM Ventas
                WHERE VentaGuid = @Guid";
            cmd.Parameters.AddWithValue("@Guid", ventaGuid.ToString());

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapearVenta(reader) : null;
        }

        private static Venta MapearVenta(Microsoft.Data.Sqlite.SqliteDataReader reader)
        {
            return new Venta
            {
                Id = reader.GetInt32(0),
                VentaGuid = Guid.Parse(reader.GetString(1)),
                ZapatoId = reader.GetInt32(2),
                CodigoReferencia = reader.GetString(3),
                TallaVendida = reader.GetString(4),
                CantidadPares = reader.GetInt32(5),
                PrecioCompraUnitario = reader.GetDecimal(6),
                PrecioVentaUnitario = reader.GetDecimal(7),
                TotalVenta = reader.GetDecimal(8),
                GananciaTotal = reader.GetDecimal(9),
                FechaHora = DateTime.Parse(reader.GetString(10), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind),
                SyncEstado = (SyncEstado)reader.GetInt32(11)
            };
        }
    }
}
