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
                    cmdMov.Parameters.AddWithValue("@Tipo", movimiento.TipoMovimiento);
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
    }
}