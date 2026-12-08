using Entidades;
using Microsoft.Data.Sqlite;
using System;
using System.Globalization;

namespace Datos.Sqlite
{
    public class RepositorioMovimientoStockSqlite
    {
        private readonly ConexionSqlite _conexion;
        private readonly RepositorioZapatoSqlite _repositorioZapato;

        public RepositorioMovimientoStockSqlite(
            ConexionSqlite conexion,
            RepositorioZapatoSqlite repositorioZapato)
        {
            _conexion = conexion;
            _repositorioZapato = repositorioZapato;
        }

        public void RegistrarMovimientoYActualizarStock(MovimientoStock movimiento, int nuevoStock)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var tx = conn.BeginTransaction();

            try
            {
                using (var cmdMov = conn.CreateCommand())
                {
                    cmdMov.Transaction = tx;
                    cmdMov.CommandText = @"
                        INSERT INTO MovimientosStock
                            (MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado)
                        VALUES
                            (@Guid, @ZapatoId, @Tipo, @Cantidad, @Motivo, @FechaHora, @SyncEstado)";

                    cmdMov.Parameters.AddWithValue("@Guid", movimiento.MovimientoGuid.ToString());
                    cmdMov.Parameters.AddWithValue("@ZapatoId", movimiento.ZapatoId);
                    cmdMov.Parameters.AddWithValue("@Tipo", movimiento.TipoMovimiento.ToString());
                    cmdMov.Parameters.AddWithValue("@Cantidad", movimiento.Cantidad);
                    cmdMov.Parameters.AddWithValue("@Motivo", movimiento.Motivo);
                    cmdMov.Parameters.AddWithValue("@FechaHora", movimiento.FechaHora.ToString("o", CultureInfo.InvariantCulture));
                    cmdMov.Parameters.AddWithValue("@SyncEstado", movimiento.SyncEstado);
                    cmdMov.ExecuteNonQuery();
                }

                using (var cmdStock = conn.CreateCommand())
                {
                    cmdStock.Transaction = tx;
                    cmdStock.CommandText = @"
                        UPDATE Zapatos
                        SET Stock = @NuevoStock,
                            SyncEstado = 0
                        WHERE Id = @ZapatoId";

                    cmdStock.Parameters.AddWithValue("@NuevoStock", nuevoStock);
                    cmdStock.Parameters.AddWithValue("@ZapatoId", movimiento.ZapatoId);
                    cmdStock.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<MovimientoStock> ObtenerMovimientosPorZapato(int zapatoId)
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE ZapatoId = @ZapatoId
                ORDER BY FechaHora DESC";
            cmd.Parameters.AddWithValue("@ZapatoId", zapatoId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new MovimientoStock
                {
                    Id = reader.GetInt32(0),
                    MovimientoGuid = Guid.Parse(reader.GetString(1)),
                    ZapatoId = reader.GetInt32(2),
                    TipoMovimiento = Enum.Parse<TipoMovimiento>(reader.GetString(3)),
                    Cantidad = reader.GetInt32(4),
                    Motivo = reader.GetString(5),
                    FechaHora = DateTime.Parse(reader.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    SyncEstado = (SyncEstado)reader.GetInt32(7)
                });
            }

            return lista;
        }

        public List<MovimientoStock> ObtenerMovimientosPendientesSync()
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE SyncEstado = @Pendiente
                ORDER BY FechaHora ASC";
            cmd.Parameters.AddWithValue("@Pendiente", (int)SyncEstado.Pendiente);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new MovimientoStock
                {
                    Id = reader.GetInt32(0),
                    MovimientoGuid = Guid.Parse(reader.GetString(1)),
                    ZapatoId = reader.GetInt32(2),
                    TipoMovimiento = Enum.Parse<TipoMovimiento>(reader.GetString(3)),
                    Cantidad = reader.GetInt32(4),
                    Motivo = reader.GetString(5),
                    FechaHora = DateTime.Parse(reader.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                    SyncEstado = (SyncEstado)reader.GetInt32(7)
                });
            }

            return lista;
        }

        public void ActualizarSyncEstado(int movimientoId, SyncEstado nuevoEstado)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE MovimientosStock
                SET SyncEstado = @NuevoEstado
                WHERE Id = @MovimientoId";
            cmd.Parameters.AddWithValue("@NuevoEstado", (int)nuevoEstado);
            cmd.Parameters.AddWithValue("@MovimientoId", movimientoId);
            cmd.ExecuteNonQuery();
        }
    }
}