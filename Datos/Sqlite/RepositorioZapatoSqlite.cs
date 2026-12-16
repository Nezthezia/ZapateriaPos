using System;
using System.Collections.Generic;
using System.Globalization;
using Entidades;
using Microsoft.Data.Sqlite;

namespace Datos.Sqlite
{
    public class RepositorioZapatoSqlite
    {
        private readonly ConexionSqlite _conexion;

        public RepositorioZapatoSqlite(ConexionSqlite conexion)
        {
            _conexion = conexion;
        }

        public void BorrarZapatoPorId(int zapatoId)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Zapatos WHERE Id = @ZapatoId";
            cmd.Parameters.AddWithValue("@ZapatoId", zapatoId);
            int filasAfectadas = cmd.ExecuteNonQuery();
            if (filasAfectadas == 0)
            {
                throw new InvalidOperationException($"No se pudo borrar el zapato con Id {zapatoId} porque no existe.");
            }
        }

        public List<Zapato> ObtenerZapatos()
        {
            var lista = new List<Zapato>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                       TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado
                FROM Zapatos
                ORDER BY Marca, CodigoMarca";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Zapato
                {
                    Id = reader.GetInt32(0),
                    ZapatoGuid = Guid.Parse(reader.GetString(1)),
                    CodigoMarca = reader.GetString(2),
                    CodigoBarras = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Color = reader.GetString(5),
                    TallaMx = reader.GetString(6),
                    TallaEu = reader.GetString(7),
                    TallaUe = reader.GetString(8),
                    PrecioCompra = reader.GetDecimal(9),
                    PrecioVenta = reader.GetDecimal(10),
                    Stock = reader.GetInt32(11),
                    SyncEstado = (SyncEstado)reader.GetInt32(12)
                });
            }

            return lista;
        }

        public List<Zapato> ObtenerZapatosPorMarca(string marca)
        {
            var lista = new List<Zapato>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                       TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado
                FROM Zapatos
                WHERE UPPER(TRIM(Marca)) = @Marca
                ORDER BY CodigoMarca";
            cmd.Parameters.AddWithValue("@Marca", marca);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Zapato
                {
                    Id = reader.GetInt32(0),
                    ZapatoGuid = Guid.Parse(reader.GetString(1)),
                    CodigoMarca = reader.GetString(2),
                    CodigoBarras = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Color = reader.GetString(5),
                    TallaMx = reader.GetString(6),
                    TallaEu = reader.GetString(7),
                    TallaUe = reader.GetString(8),
                    PrecioCompra = reader.GetDecimal(9),
                    PrecioVenta = reader.GetDecimal(10),
                    Stock = reader.GetInt32(11),
                    SyncEstado = (SyncEstado)reader.GetInt32(12)
                });
            }
            return lista;
        }

        public List<Zapato> ObtenerZapatosPorCodigoMarca(string codigoMarca)
        {
            var lista = new List<Zapato>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                       TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado
                FROM Zapatos
                WHERE UPPER(TRIM(CodigoMarca)) = @CodigoMarca";
            cmd.Parameters.AddWithValue("@CodigoMarca", codigoMarca);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Zapato
                {
                    Id = reader.GetInt32(0),
                    ZapatoGuid = Guid.Parse(reader.GetString(1)),
                    CodigoMarca = reader.GetString(2),
                    CodigoBarras = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Color = reader.GetString(5),
                    TallaMx = reader.GetString(6),
                    TallaEu = reader.GetString(7),
                    TallaUe = reader.GetString(8),
                    PrecioCompra = reader.GetDecimal(9),
                    PrecioVenta = reader.GetDecimal(10),
                    Stock = reader.GetInt32(11),
                    SyncEstado = (SyncEstado)reader.GetInt32(12)
                });
            }
            return lista;
        }

        public Zapato? ObtenerZapatoPorCodigoBarras(string codigoBarras)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                       TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado
                FROM Zapatos
                WHERE TRIM(CodigoBarras) = @CodigoBarras";
            cmd.Parameters.AddWithValue("@CodigoBarras", codigoBarras);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Zapato
                {
                    Id = reader.GetInt32(0),
                    ZapatoGuid = Guid.Parse(reader.GetString(1)),
                    CodigoMarca = reader.GetString(2),
                    CodigoBarras = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Color = reader.GetString(5),
                    TallaMx = reader.GetString(6),
                    TallaEu = reader.GetString(7),
                    TallaUe = reader.GetString(8),
                    PrecioCompra = reader.GetDecimal(9),
                    PrecioVenta = reader.GetDecimal(10),
                    Stock = reader.GetInt32(11),
                    SyncEstado = (SyncEstado)reader.GetInt32(12)
                };
            }
            return null;
        }

        public int ObtenerStockActual(int zapatoId)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Stock FROM Zapatos WHERE Id = @ZapatoId";
            cmd.Parameters.AddWithValue("@ZapatoId", zapatoId);

            object? resultado = cmd.ExecuteScalar();
            if (resultado == null || resultado == DBNull.Value)
                throw new InvalidOperationException($"No existe un zapato con Id {zapatoId}.");

            return Convert.ToInt32(resultado, CultureInfo.InvariantCulture);
        }

        public void InsertarZapato(Zapato zapato)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Zapatos
                    (ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                     TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado)
                VALUES
                    (@Guid, @CodigoMarca, @CodigoBarras, @Marca, @Color,
                     @TallaMx, @TallaEu, @TallaUe, @PrecioCompra, @PrecioVenta, @Stock, @SyncEstado)";

            cmd.Parameters.AddWithValue("@Guid", zapato.ZapatoGuid.ToString());
            cmd.Parameters.AddWithValue("@CodigoMarca", zapato.CodigoMarca);
            cmd.Parameters.AddWithValue("@CodigoBarras", zapato.CodigoBarras);
            cmd.Parameters.AddWithValue("@Marca", zapato.Marca);
            cmd.Parameters.AddWithValue("@Color", zapato.Color);
            cmd.Parameters.AddWithValue("@TallaMx", zapato.TallaMx);
            cmd.Parameters.AddWithValue("@TallaEu", zapato.TallaEu);
            cmd.Parameters.AddWithValue("@TallaUe", zapato.TallaUe);
            cmd.Parameters.AddWithValue("@PrecioCompra", zapato.PrecioCompra.ToString(CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@PrecioVenta", zapato.PrecioVenta.ToString(CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Stock", zapato.Stock);
            cmd.Parameters.AddWithValue("@SyncEstado", zapato.SyncEstado);

            cmd.ExecuteNonQuery();
        }
        
        public void ActualizarZapato(Zapato zapato)
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Zapatos
                SET CodigoMarca = @CodigoMarca,
                    CodigoBarras = @CodigoBarras,
                    Marca = @Marca,
                    Color = @Color,
                    TallaMx = @TallaMx,
                    TallaEu = @TallaEu,
                    TallaUe = @TallaUe,
                    PrecioCompra = @PrecioCompra,
                    PrecioVenta = @PrecioVenta,
                    Stock = @Stock,
                    SyncEstado = @SyncEstado
                WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@CodigoMarca", zapato.CodigoMarca);
            cmd.Parameters.AddWithValue("@CodigoBarras", zapato.CodigoBarras);
            cmd.Parameters.AddWithValue("@Marca", zapato.Marca);
            cmd.Parameters.AddWithValue("@Color", zapato.Color);
            cmd.Parameters.AddWithValue("@TallaMx", zapato.TallaMx);
            cmd.Parameters.AddWithValue("@TallaEu", zapato.TallaEu);
            cmd.Parameters.AddWithValue("@TallaUe", zapato.TallaUe);
            cmd.Parameters.AddWithValue("@PrecioCompra", zapato.PrecioCompra.ToString(CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@PrecioVenta", zapato.PrecioVenta.ToString(CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("@Stock", zapato.Stock);
            cmd.Parameters.AddWithValue("@SyncEstado", zapato.SyncEstado);
            cmd.Parameters.AddWithValue("@Id", zapato.Id);
            int filasAfectadas = cmd.ExecuteNonQuery();
            if (filasAfectadas == 0)
            {
                throw new InvalidOperationException($"No se pudo actualizar el zapato con Id {zapato.Id} porque no existe.");
            }
        }

        public List<Zapato> BuscarZapatosPorTalla(string talla, SistemaTalla sistema = SistemaTalla.MX)
        {
            var lista = new List<Zapato>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            string filtroTalla = sistema switch
            {
                SistemaTalla.MX => "TallaMx",
                SistemaTalla.EU => "TallaEu",
                SistemaTalla.US => "TallaUe",
                _ => throw new ArgumentException("Sistema de talla no soportado.", nameof(sistema))
            };
            cmd.CommandText = @"
                SELECT Id, ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                       TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado
                FROM Zapatos
                WHERE " + filtroTalla + @" = @Talla
                ORDER BY CodigoMarca";
            cmd.Parameters.AddWithValue("@Talla", talla);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Zapato
                {
                    Id = reader.GetInt32(0),
                    ZapatoGuid = Guid.Parse(reader.GetString(1)),
                    CodigoMarca = reader.GetString(2),
                    CodigoBarras = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Color = reader.GetString(5),
                    TallaMx = reader.GetString(6),
                    TallaEu = reader.GetString(7),
                    TallaUe = reader.GetString(8),
                    PrecioCompra = reader.GetDecimal(9),
                    PrecioVenta = reader.GetDecimal(10),
                    Stock = reader.GetInt32(11),
                    SyncEstado = (SyncEstado)reader.GetInt32(12)
                });
            }
            return lista;
        }

        public List<Zapato> ObtenerZapatosPendientesSync()
        {
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Stock FROM Zapatos WHERE SyncEstado = @SyncEstado";
            cmd.Parameters.AddWithValue("@SyncEstado", (int)SyncEstado.Pendiente);
            using var reader = cmd.ExecuteReader();
            var lista = new List<Zapato>();
            while (reader.Read())
            {
                lista.Add(new Zapato
                {
                    Stock = reader.GetInt32(0)
                });
            }
            return lista;
        }

        public List<Zapato> ObtenerZapatosStockBajo(int umbralMinimo)
        {
            var lista = new List<Zapato>();
            using var conn = _conexion.CrearConexionAbierta();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, ZapatoGuid, CodigoMarca, CodigoBarras, Marca, Color,
                       TallaMx, TallaEu, TallaUe, PrecioCompra, PrecioVenta, Stock, SyncEstado
                FROM Zapatos
                WHERE Stock < @UmbralMinimo
                ORDER BY Stock ASC";
            cmd.Parameters.AddWithValue("@UmbralMinimo", umbralMinimo);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Zapato
                {
                    Id = reader.GetInt32(0),
                    ZapatoGuid = Guid.Parse(reader.GetString(1)),
                    CodigoMarca = reader.GetString(2),
                    CodigoBarras = reader.GetString(3),
                    Marca = reader.GetString(4),
                    Color = reader.GetString(5),
                    TallaMx = reader.GetString(6),
                    TallaEu = reader.GetString(7),
                    TallaUe = reader.GetString(8),
                    PrecioCompra = reader.GetDecimal(9),
                    PrecioVenta = reader.GetDecimal(10),
                    Stock = reader.GetInt32(11),
                    SyncEstado = (SyncEstado)reader.GetInt32(12)
                });
            }
            return lista;
        }
    }
}