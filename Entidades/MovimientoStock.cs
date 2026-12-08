using System;

namespace Entidades
{
    public class MovimientoStock
    {
        public int Id { get; set; }
        public Guid MovimientoGuid { get; set; } = Guid.NewGuid();
        public int ZapatoId { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; } = TipoMovimiento.Entrada;
        public int Cantidad { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public SyncEstado SyncEstado { get; set; } = SyncEstado.Pendiente;
    }
}