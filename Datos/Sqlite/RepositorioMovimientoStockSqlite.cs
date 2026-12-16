using Entidades;
using Microsoft.Data.Sqlite;
using System;
using System.Globalization;

namespace Datos.Sqlite
{
    public class RepositorioMovimientoStockSqlite
    {
        private readonly ConexionSqlite _conexion;

        public RepositorioMovimientoStockSqlite(
            ConexionSqlite conexion)
        {
            _conexion = conexion;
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
                    cmdMov.Parameters.AddWithValue("@Tipo", (int)movimiento.TipoMovimiento);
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

        public List<MovimientoStock> ObtenerMovimientoPorIdsZapatos(List<int> ids, 
            TipoMovimiento tipo = TipoMovimiento.Todos ,int pagina = 0, int tamPagina = 10)
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();


            if (ids.Count == 0)
            {
                return lista;
            }

            var parametrosIds = new List<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                string parametro = $"@ZapatoId{i}";
                parametrosIds.Add(parametro);
                cmd.Parameters.AddWithValue(parametro, ids[i]);
            }

            cmd.CommandText = $@"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE ZapatoId IN ({string.Join(", ", parametrosIds)})
                  AND (@Todos = 1 OR TipoMovimiento = @Tipo)
                ORDER BY FechaHora DESC
                LIMIT @TamPagina OFFSET @Offset;";
            AgregarParametrosTipoYPaginacion(cmd, tipo, pagina, tamPagina);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearMovimiento(reader));
            }

            return lista;
        }

        public List<MovimientoStock> ObtenerMovimientoStockPorPagina(int pagina = 0, int tamanoPagina = 10,
            TipoMovimiento tipo = TipoMovimiento.Todos)
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE (@Todos = 1 OR TipoMovimiento = @Tipo)
                ORDER BY Id DESC
                LIMIT @TamPagina OFFSET @Offset;";
            AgregarParametrosTipoYPaginacion(cmd, tipo, pagina, tamanoPagina);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearMovimiento(reader));
            }

            return lista;
        }

        public List<MovimientoStock> ObtenerMovimientosPorZapato(int zapatoId,
            TipoMovimiento tipo = TipoMovimiento.Todos, int pagina = 0, int tamPagina = 10)
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE ZapatoId = @ZapatoId
                  AND (@Todos = 1 OR TipoMovimiento = @Tipo)
                ORDER BY FechaHora DESC
                LIMIT @TamPagina OFFSET @Offset;";
            cmd.Parameters.AddWithValue("@ZapatoId", zapatoId);
            AgregarParametrosTipoYPaginacion(cmd, tipo, pagina, tamPagina);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearMovimiento(reader));
            }

            return lista;
        }

        public List<MovimientoStock> ObtenerMovimientoPorIDMovimiento(int id,
            TipoMovimiento tipo = TipoMovimiento.Todos, int pagina = 0, int tamPagina = 10)
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE Id = @id
                  AND (@Todos = 1 OR TipoMovimiento = @Tipo)
                ORDER BY FechaHora DESC
                LIMIT @TamPagina OFFSET @Offset";
            cmd.Parameters.AddWithValue("@id", id);
            AgregarParametrosTipoYPaginacion(cmd, tipo, pagina, tamPagina);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearMovimiento(reader));
            }

            return lista;
        }

        public List<MovimientoStock> ObtenerMovimientosPendientesSync(int pagina = 0, int tamPagina = 10,
            TipoMovimiento tipo = TipoMovimiento.Todos)
        {
            var lista = new List<MovimientoStock>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, MovimientoGuid, ZapatoId, TipoMovimiento, Cantidad, Motivo, FechaHora, SyncEstado
                FROM MovimientosStock
                WHERE SyncEstado = @Pendiente
                  AND (@Todos = 1 OR TipoMovimiento = @Tipo)
                ORDER BY FechaHora ASC
                LIMIT @TamPagina OFFSET @Offset";
            cmd.Parameters.AddWithValue("@Pendiente", (int)SyncEstado.Pendiente);
            AgregarParametrosTipoYPaginacion(cmd, tipo, pagina, tamPagina);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(MapearMovimiento(reader));
            }

            return lista;
        }

        public void ActualizarSyncEstado(int movimientoId, SyncEstado nuevoEstado,
            int pagina = 0, int tamPagina = 10)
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

        private static void AgregarParametrosTipoYPaginacion(SqliteCommand cmd, TipoMovimiento tipo, int pagina, int tamPagina)
        {

            cmd.Parameters.AddWithValue("@Todos", tipo == TipoMovimiento.Todos ? 1 : 0);
            cmd.Parameters.AddWithValue("@Tipo", (int)tipo);
            cmd.Parameters.AddWithValue("@TamPagina", tamPagina);
            cmd.Parameters.AddWithValue("@Offset", checked(pagina * tamPagina));
        }

        private static MovimientoStock MapearMovimiento(SqliteDataReader reader)
        {
            return new MovimientoStock
            {
                Id = reader.GetInt32(0),
                MovimientoGuid = Guid.Parse(reader.GetString(1)),
                ZapatoId = reader.GetInt32(2),
                TipoMovimiento = (TipoMovimiento)reader.GetInt32(3),
                Cantidad = reader.GetInt32(4),
                Motivo = reader.GetString(5),
                FechaHora = DateTime.Parse(reader.GetString(6), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                SyncEstado = (SyncEstado)reader.GetInt32(7)
            };
        }
    }
}