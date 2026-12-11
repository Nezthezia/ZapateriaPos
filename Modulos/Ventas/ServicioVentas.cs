using System;
using System.Collections.Generic;
using System.Linq;
using Datos.Sqlite;
using Entidades;

namespace Modulos.Ventas
{
    public class ServicioVentas
    {
        private readonly RepositorioVentaSqlite _repositorioVentaSqlite;

        public ServicioVentas(RepositorioVentaSqlite repositorioVentaSqlite)
        {
            _repositorioVentaSqlite = repositorioVentaSqlite;
        }

        public void RegistrarVenta(Venta venta)
        {
            if (venta == null)
            {
                throw new ArgumentNullException(nameof(venta), "La venta no puede ser nula.");
            }

            if (venta.Detalles == null || venta.Detalles.Count == 0)
            {
                throw new ArgumentException("La venta debe incluir al menos un zapato en el detalle.", nameof(venta.Detalles));
            }

            if (venta.VentaGuid == Guid.Empty)
            {
                venta.VentaGuid = Guid.NewGuid();
            }

            int cantidadTotalPares = 0;
            decimal totalVenta = 0m;
            decimal gananciaTotal = 0m;

            for (int i = 0; i < venta.Detalles.Count; i++)
            {
                VentaDetalle detalle = venta.Detalles[i];

                if (detalle == null)
                {
                    throw new ArgumentException($"El detalle en la posición {i} no puede ser nulo.", nameof(venta.Detalles));
                }
                if (detalle.ZapatoId <= 0)
                {
                    throw new ArgumentException($"El Id del zapato en el detalle #{i + 1} debe ser mayor que cero.", nameof(detalle.ZapatoId));
                }
                if (string.IsNullOrWhiteSpace(detalle.CodigoReferencia))
                {
                    throw new ArgumentException($"El código de referencia en el detalle #{i + 1} no puede estar vacío.", nameof(detalle.CodigoReferencia));
                }
                if (string.IsNullOrWhiteSpace(detalle.TallaVendida))
                {
                    throw new ArgumentException($"La talla vendida en el detalle #{i + 1} no puede estar vacía.", nameof(detalle.TallaVendida));
                }
                if (detalle.CantidadPares <= 0)
                {
                    throw new ArgumentException($"La cantidad de pares en el detalle #{i + 1} debe ser mayor que cero.", nameof(detalle.CantidadPares));
                }
                if (detalle.PrecioCompraUnitario <= 0)
                {
                    throw new ArgumentException($"El precio de compra unitario en el detalle #{i + 1} debe ser mayor que cero.", nameof(detalle.PrecioCompraUnitario));
                }
                if (detalle.PrecioVentaUnitario <= 0)
                {
                    throw new ArgumentException($"El precio de venta unitario en el detalle #{i + 1} debe ser mayor que cero.", nameof(detalle.PrecioVentaUnitario));
                }

                detalle.Subtotal = detalle.CantidadPares * detalle.PrecioVentaUnitario;
                detalle.Ganancia = (detalle.PrecioVentaUnitario - detalle.PrecioCompraUnitario) * detalle.CantidadPares;

                cantidadTotalPares += detalle.CantidadPares;
                totalVenta += detalle.Subtotal;
                gananciaTotal += detalle.Ganancia;
            }

            venta.CantidadTotalPares = cantidadTotalPares;
            venta.TotalVenta = totalVenta;
            venta.GananciaTotal = gananciaTotal;

            if (venta.TotalVenta <= 0)
            {
                throw new InvalidOperationException("El total de la venta debe ser mayor que cero.");
            }

            _repositorioVentaSqlite.RegistrarVenta(venta);
        }

        public List<Venta> ObtenerVentasDia()
        {
            return _repositorioVentaSqlite.ObtenerVentasPorDia(DateTime.Now);
        }

        public void ActualizarEstadoSyncVenta(int idVenta, SyncEstado nuevoEstado)
        {
            if (idVenta <= 0)
            {
                throw new ArgumentException("El Id de la venta debe ser mayor que cero.", nameof(idVenta));
            }

            _repositorioVentaSqlite.ActualizarSyncEstado(idVenta, nuevoEstado);
        }

        public List<Venta> ObtenerVentasPorRango(DateTime inicioMes, DateTime finMes)
        {
            if (inicioMes > finMes)
            {
                throw new ArgumentException("La fecha de inicio del mes no puede ser mayor que la fecha de fin del mes.");
            }

            return _repositorioVentaSqlite.ObtenerVentasPorRango(inicioMes, finMes);
        }

        public List<Venta> ObtenerVentasMes()
        {
            DateTime inicioMes = new(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime finMes = inicioMes.AddMonths(1).AddDays(-1);
            return _repositorioVentaSqlite.ObtenerVentasPorRango(inicioMes, finMes);
        }

        public List<Venta> ObtenerVentasPendientesSync()
        {
            return _repositorioVentaSqlite.ObtenerVentasPendientesSync();
        }

        public Venta? ObtenerVentaPorGuid(Guid ventaGuid)
        {
            if (ventaGuid == Guid.Empty)
            {
                throw new ArgumentException("El Guid de la venta no puede estar vacío.", nameof(ventaGuid));
            }

            return _repositorioVentaSqlite.ObtenerVentaPorGuid(ventaGuid);
        }
    }
}