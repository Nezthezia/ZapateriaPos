namespace Entidades
{
    public class Zapato
    {
        public int Id { get; set; }
        public Guid ZapatoGuid { get; set; } = Guid.NewGuid();
        public string CodigoMarca { get; set; } = string.Empty;
        public string CodigoBarras { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string TallaMx { get; set; } = string.Empty;
        public string TallaEu { get; set; } = string.Empty;
        public string TallaUe { get; set; } = string.Empty;
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public SyncEstado SyncEstado { get; set; } = SyncEstado.Pendiente;

        public decimal GananciaUnitaria => PrecioVenta - PrecioCompra;
    }
}