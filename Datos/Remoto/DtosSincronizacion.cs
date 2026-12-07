using System;
using System.Collections.Generic;
using Entidades;

namespace Datos.Remoto
{
    public class RespuestaEstadoLicenciaDto
    {
        public Guid CuentaGuid { get; set; }
        public EstadoPago EstadoPago { get; set; } = EstadoPago.Inactivo;
        public DateTime? FechaVencimiento { get; set; }
    }

    public class PaqueteSyncDto
    {
        public Guid CuentaGuid { get; set; }
        public List<Zapato> Zapatos { get; set; } = new();
        public List<Venta> Ventas { get; set; } = new();
        public List<MovimientoStock> Movimientos { get; set; } = new();
    }
}