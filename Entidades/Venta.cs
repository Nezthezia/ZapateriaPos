using System;

namespace Entidades
{
    public class Venta
    {
        public int Id { get; set; }
        public Guid VentaGuid { get; set; } = Guid.NewGuid();
        public int ZapatoId { get; set; }
        public string CodigoReferencia { get; set; } = string.Empty;
        public string TallaVendida { get; set; } = string.Empty;
        public int CantidadPares { get; set; }
        public decimal PrecioCompraUnitario { get; set; }
        public decimal PrecioVentaUnitario { get; set; }
        public decimal TotalVenta { get; set; }
        public decimal GananciaTotal { get; set; }
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public SyncEstado SyncEstado { get; set; } = SyncEstado.Pendiente;
    }
}