using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Entidades;
using Modulos.Catalogo;
using Modulos.Ventas;

namespace UI
{
    public partial class FrmVentas : Form
    {
        private readonly ServicioVentas _servicioVentas;
        private readonly ServicioCatalogo _servicioCatalogo;

        private readonly List<Zapato> _carrito = new();
        private Zapato? _zapatoSeleccionado;
        private bool _mostrandoVentasDia = false;

        public FrmVentas(ServicioVentas servicioVentas, ServicioCatalogo servicioCatalogo)
        {
            _servicioVentas = servicioVentas;
            _servicioCatalogo = servicioCatalogo;
            InitializeComponent();
        }

        private void BtnCobrar_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException("Funcionalidad de cobro aún no implementada.");
        }

        private void FrmVentas_Load(object? sender, EventArgs e)
        {
            MostrarVistaCarrito();
            txtCodigoBarras.Focus();
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            string barras = txtCodigoBarras.Text.Trim();
            string codMarca = txtCodigoMarca.Text.Trim();
            string marca = txtMarca.Text.Trim();
            string criterio;

            List<Zapato> coincidencias = new();

            if (!string.IsNullOrWhiteSpace(barras))
            {
                criterio = barras;
                Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(barras);
                if (zapato != null)
                    coincidencias.Add(zapato);
            }
            else if (!string.IsNullOrWhiteSpace(codMarca))
            {
                criterio = codMarca;
                coincidencias = _servicioCatalogo.ObtenerZapatosPorCodigoMarca(codMarca);
            }
            else if (!string.IsNullOrWhiteSpace(marca))
            {
                criterio = marca;
                coincidencias = _servicioCatalogo.ObtenerZapatosPorMarca(marca);
            }
            else
            {
                MessageBox.Show("Escribe un código de barras, código de marca o marca para buscar.",
                    "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (coincidencias.Count == 0)
            {
                MessageBox.Show($"No se encontró ningún calzado con el criterio: {criterio}",
                    "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Si hay 1 resultado, se selecciona directo; si hay varios, toma el primero o deja elegir en lista/grid
            SeleccionarZapato(coincidencias[0]);
            _carrito.Add(_zapatoSeleccionado!);
            RefrescarCarrito();
            LimpiarCamposBusqueda();
        }

        private void SeleccionarZapato(Zapato zapato)
        {
            _zapatoSeleccionado = zapato;
            lblSeleccionado.Text = $"Seleccionado: {zapato.Marca} | Cód: {zapato.CodigoMarca} | MX {zapato.TallaMx} | Stock: {zapato.Stock} | ${zapato.PrecioVenta:F2}";
        }

        private void BtnAlternarVista_Click(object? sender, EventArgs e)
        {
            if (_mostrandoVentasDia)
                MostrarVistaCarrito();
            else
                MostrarVistaVentasDia();
        }

        private void MostrarVistaCarrito()
        {
            _mostrandoVentasDia = false;
            btnAlternarVista.Text = "Ver ventas del día";
            btnCobrar.Enabled = true;
            RefrescarCarrito();
        }

        private void MostrarVistaVentasDia()
        {
            _mostrandoVentasDia = true;
            btnAlternarVista.Text = "Agregar venta";
            btnCobrar.Enabled = false;

            List<Venta> ventas = _servicioVentas.ObtenerVentasDia();
            gridCarrito.DataSource = null;
            gridCarrito.DataSource = ventas;

            int totalPares = ventas.Sum(v => v.CantidadTotalPares);
            decimal totalVendido = ventas.Sum(v => v.TotalVenta);
            decimal gananciaDia = ventas.Sum(v => v.GananciaTotal);
            lblResumen.Text = $"Ventas del día — Pares: {totalPares}  |  Total: ${totalVendido:F2}  |  Ganancia: ${gananciaDia:F2}";
        }

        private void RefrescarCarrito()
        {
            gridCarrito.DataSource = null;
            gridCarrito.DataSource = _carrito.ToList();

            int pares = _carrito.Count;
            decimal total = _carrito.Sum(z => z.PrecioVenta);
            decimal ganancia = _carrito.Sum(z => z.PrecioVenta - z.PrecioCompra);
            lblResumen.Text = $"Carrito — Pares: {pares}  |  Total: ${total:F2}  |  Ganancia: ${ganancia:F2}";
        }

        private void LimpiarCamposBusqueda()
        {
            txtCodigoBarras.Clear();
            txtCodigoMarca.Clear();
            txtMarca.Clear();
            txtCodigoBarras.Focus();
        }
    }
}