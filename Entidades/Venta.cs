using System;

namespace Entidades
{
    public class Venta
    {
        public int Id { get; set; }
        public Guid VentaGuid { get; set; } = Guid.NewGuid();
        public int CantidadTotalPares { get; set; }
        public decimal PagoCliente { get; set; }
        public decimal CambioCliente { get; set; }
        public decimal TotalVenta { get; set; }
        public decimal GananciaTotal { get; set; }
        public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public SyncEstado SyncEstado { get; set; } = SyncEstado.Pendiente;

        public List<VentaDetalle> Detalles { get; set; } = new();
    }
}