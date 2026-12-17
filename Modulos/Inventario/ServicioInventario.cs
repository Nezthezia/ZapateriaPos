using Datos.Sqlite;
using DocumentFormat.OpenXml.Office2010.Excel;
using Entidades;
using System;
using System.Collections.Generic;
using System.Text;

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

        public List<MovimientoStock> ConsultarMovimientosPorPaginacion(int pagina = 0, int tampagina = 10,
            TipoMovimiento tipo = TipoMovimiento.Todos)
        {
            if(pagina < 0 || tampagina <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"{(pagina < 0 ? "pagina " 
                    : "tamanio de la pagina ")} no debe ser 0 o menor a 0");
            }

            var lista = _repositorioMovimientoStockSqlite.ObtenerMovimientoStockPorPagina(pagina, tampagina, tipo);
            return lista;
        }

        public void RegistrarMovimientoStock(MovimientoStock movimiento)
        {
            if (movimiento.ZapatoId <= 0)
            {
                throw new ArgumentException("El ID del zapato no es válido.");
            }

            if (movimiento.Motivo.Length > 120)
                movimiento.Motivo = movimiento.Motivo[..120];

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

            _repositorioMovimientoStockSqlite.RegistrarMovimientoYActualizarStock(movimiento, nuevoStock);
        }

        public List<MovimientoStock> ConsultarHistorialZapatoPorID(int zapatoId,
            TipoMovimiento tipo = TipoMovimiento.Todos, int pagina = 0, int tamPagina = 10)
        {
            if(zapatoId <= 0)
            {
                throw new ArgumentException("El ID del zapato no es válido.");
            }
            if (pagina < 0 || tamPagina <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"{(pagina < 0 ? "pagina "
                    : "tamanio de la pagina ")} no debe ser 0 o menor a 0");
            }

            var lista = _repositorioMovimientoStockSqlite.ObtenerMovimientosPorZapato(zapatoId, tipo, pagina, tamPagina);

            var filtrados = tipo switch
            {
                TipoMovimiento.Entrada => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Entrada).ToList(),
                TipoMovimiento.Salida => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Salida).ToList(),
                TipoMovimiento.Ajuste => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Ajuste).ToList(),
                TipoMovimiento.Traspaso => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Traspaso).ToList(),
                TipoMovimiento.Todos => lista.ToList(),
                _ => [] 
            };

            return filtrados;
        }

        public List<MovimientoStock> ConsultarMovimientosMedianteZapatosId(List<Zapato> zapatos,
            TipoMovimiento tipo = TipoMovimiento.Todos, int pagina = 0, int tamPagina = 10)
        {
            if(zapatos.Count < 1)
            {
                return [];
            }
            if (pagina < 0 || tamPagina <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"{(pagina < 0 ? "pagina "
                    : "tamanio de la pagina ")} no debe ser 0 o menor a 0");
            }

            List<int> ids = zapatos.Select(z => z.Id).ToList();

            var lista = _repositorioMovimientoStockSqlite.ObtenerMovimientoPorIdsZapatos(ids, tipo, pagina, tamPagina);

            var filtrados = tipo switch
            {
                TipoMovimiento.Entrada => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Entrada).ToList(),
                TipoMovimiento.Salida => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Salida).ToList(),
                TipoMovimiento.Ajuste => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Ajuste).ToList(),
                TipoMovimiento.Traspaso => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Traspaso).ToList(),
                TipoMovimiento.Todos => lista.ToList(),
                _ => []
            };

            return filtrados;
        }

        public List<MovimientoStock> ConsultarPorIDMovimiento(int id,
            TipoMovimiento tipo = TipoMovimiento.Todos, int pagina = 0, int tamPagina = 10)
        {
            if (id <= 0)
            {
                throw new ArgumentException("El ID del zapato no es válido.");
            }
            if (pagina < 0 || tamPagina <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"{(pagina < 0 ? "pagina "
                    : "tamanio de la pagina ")} no debe ser 0 o menor a 0");
            }

            var lista = _repositorioMovimientoStockSqlite.ObtenerMovimientoPorIDMovimiento(id, tipo, pagina, tamPagina);

            var filtrados = tipo switch
            {
                TipoMovimiento.Entrada => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Entrada).ToList(),
                TipoMovimiento.Salida => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Salida).ToList(),
                TipoMovimiento.Ajuste => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Ajuste).ToList(),
                TipoMovimiento.Traspaso => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Traspaso).ToList(),
                TipoMovimiento.Todos => lista.ToList(),
                _ => []
            };

            return filtrados;
        }

        public List<MovimientoStock> ConsultarPorCodigoDeBarras(Zapato? zapato, string codigo,
            int pagina = 0, int tamPagina = 10,
            TipoMovimiento tipo = TipoMovimiento.Todos)
        {
            if (zapato == null)
            {
                throw new ArgumentException($"El codigo {codigo} no existe");
            }
            if (pagina < 0 || tamPagina <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"{(pagina < 0 ? "pagina "
                    : "tamanio de la pagina ")} no debe ser 0 o menor a 0");
            }

            var lista = _repositorioMovimientoStockSqlite.ObtenerMovimientosPorZapato(zapato.Id, tipo);

            var filtrados = tipo switch
            {
                TipoMovimiento.Entrada => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Entrada).ToList(),
                TipoMovimiento.Salida => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Salida).ToList(),
                TipoMovimiento.Ajuste => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Ajuste).ToList(),
                TipoMovimiento.Traspaso => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Traspaso).ToList(),
                TipoMovimiento.Todos => lista.ToList(),
                _ => []
            };

            return filtrados;
        }

        public List<MovimientoStock> ConsultarPorCodigoDeZapato(List<Zapato> zapatos,
            TipoMovimiento tipo = TipoMovimiento.Todos, int pagina = 0, int tamPagina = 10)
        {
            if(zapatos.Count < 1)
            {
                return [];
            }
            if (pagina < 0 || tamPagina <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    $"{(pagina < 0 ? "pagina "
                    : "tamanio de la pagina ")} no debe ser 0 o menor a 0");
            }

            List<int> ids = zapatos.Select(z => z.Id).ToList();

            var lista = _repositorioMovimientoStockSqlite.ObtenerMovimientoPorIdsZapatos(ids, tipo, pagina, tamPagina);

            var filtrados = tipo switch
            {
                TipoMovimiento.Entrada => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Entrada).ToList(),
                TipoMovimiento.Salida => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Salida).ToList(),
                TipoMovimiento.Ajuste => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Ajuste).ToList(),
                TipoMovimiento.Traspaso => lista.Where(x => x.TipoMovimiento == TipoMovimiento.Traspaso).ToList(),
                TipoMovimiento.Todos => lista.ToList(),
                _ => []
            };

            return filtrados;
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
