using Datos.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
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
            if(venta == null)
            {
                throw new ArgumentNullException(nameof(venta), "La venta no puede ser nula.");
            }
            if(venta.ZapatoId <= 0)
            {
                throw new ArgumentException("El Id del zapato debe ser mayor que cero.", nameof(venta.ZapatoId));
            }
            if (string.IsNullOrWhiteSpace(venta.CodigoReferencia))
            {
                throw new ArgumentException("El código de referencia no puede estar vacío.", nameof(venta.CodigoReferencia));
            }
            if (string.IsNullOrWhiteSpace(venta.TallaVendida))
            {
                throw new ArgumentException("La talla vendida no puede estar vacía.", nameof(venta.TallaVendida));
            }
            if (venta.CantidadPares <= 0)
            {
                throw new ArgumentException("La cantidad de pares debe ser mayor que cero.", nameof(venta.CantidadPares));
            }
            if (venta.PrecioCompraUnitario <= 0)
            {
                throw new ArgumentException("El precio de compra unitario debe ser mayor que cero.", nameof(venta.PrecioCompraUnitario));
            } 
            if(venta.PrecioVentaUnitario <= 0)
            {
                throw new ArgumentException("El precio de venta unitario debe ser mayor que cero.", nameof(venta.PrecioVentaUnitario));
            }
            
            venta.TotalVenta = venta.CantidadPares * venta.PrecioVentaUnitario;
            venta.GananciaTotal = (venta.PrecioVentaUnitario - venta.PrecioCompraUnitario) * venta.CantidadPares;

            if(venta.TotalVenta <= 0)
            {
                throw new InvalidOperationException("El total de la venta debe ser mayor que cero.");
            }
            

            _repositorioVentaSqlite.RegistrarVenta(venta);
        }
    
        public List<Venta> ObtenerVentasDia()
        { 
            return _repositorioVentaSqlite.ObtenerVentasPorDia(DateTime.Now);
        }

        public void ActualizarEstadoVenta(int idVenta, SyncEstado nuevoEstado)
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
