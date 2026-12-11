using Datos.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
using Entidades;

namespace Modulos.Inventario
{
    public class ServicioInventario
    {
        private readonly RepositorioMovimientoStockSqlite _repositorioMovimientoStockSqlite;
        private readonly RepositorioZapatoSqlite _repositorioZapatoSqlite;

        public ServicioInventario(RepositorioMovimientoStockSqlite repositorioMovimientoStockSqlite, 
            RepositorioZapatoSqlite repositorioZapatoSqlite)
        {
            _repositorioMovimientoStockSqlite = repositorioMovimientoStockSqlite;
            _repositorioZapatoSqlite = repositorioZapatoSqlite;
        }

        public void BorrarZapato(int zapatoId)
        {
            if (zapatoId <= 0)
            {
                throw new ArgumentException("El ID del zapato no es válido.");
            }
            _repositorioZapatoSqlite.BorrarZapatoPorId(zapatoId);
        }
        public void RegistrarMovimientoStock(MovimientoStock movimiento)
        {
            int stockZapato = _repositorioZapatoSqlite.ObtenerStockActual(movimiento.ZapatoId);
            int nuevoStock = movimiento.TipoMovimiento switch
            {
                TipoMovimiento.Entrada => stockZapato + movimiento.Cantidad,
                TipoMovimiento.Salida => stockZapato - movimiento.Cantidad,
                TipoMovimiento.Ajuste => movimiento.Cantidad,
                TipoMovimiento.Traspaso => stockZapato - movimiento.Cantidad,
                _ => throw new ArgumentOutOfRangeException(nameof(movimiento.TipoMovimiento), "Tipo de movimiento no válido")
            };

            if (nuevoStock < 0)
            {
                throw new InvalidOperationException("El stock no puede ser negativo.");
            }

            if(movimiento.ZapatoId <= 0)
            {
                throw new ArgumentException("El ID del zapato no es válido.");
            }

            _repositorioMovimientoStockSqlite.RegistrarMovimientoYActualizarStock(movimiento, nuevoStock);
        }

        public List<MovimientoStock> ConsultarHistorialZapato(int zapatoId)
        {
            if(zapatoId <= 0)
            {
                throw new ArgumentException("El ID del zapato no es válido.");
            }
            return _repositorioMovimientoStockSqlite.ObtenerMovimientosPorZapato(zapatoId);
        }

        public void ActualizarSyncEstado(int id_movimiento, SyncEstado nuevoEstado)
        {
            if (id_movimiento <= 0)
            {
                throw new ArgumentException("El ID del movimiento no es válido.");
            }
            _repositorioMovimientoStockSqlite.ActualizarSyncEstado(id_movimiento, nuevoEstado);
        }

        public List<Zapato> ObtenerZapatosStockBajo(int umbralMinimo)
        {
            if (umbralMinimo < 0)
            {
                throw new ArgumentException("El umbral mínimo no puede ser negativo.");
            }
            return _repositorioZapatoSqlite.ObtenerZapatosStockBajo(umbralMinimo);
        }
    }
}
