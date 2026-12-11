using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    public class VentaDetalle
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int ZapatoId { get; set; }
        public string CodigoReferencia { get; set; } = string.Empty;
        public string TallaVendida { get; set; } = string.Empty;
        public int CantidadPares { get; set; }
        public decimal PrecioCompraUnitario { get; set; }
        public decimal PrecioVentaUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Ganancia { get; set; }
    }
}
