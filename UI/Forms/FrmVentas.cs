using Entidades;
using Modulos.Catalogo;
using Modulos.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UI.Forms;

namespace UI
{
    public partial class FrmVentas : Form
    {
        private readonly ServicioVentas _servicioVentas;
        private readonly ServicioCatalogo _servicioCatalogo;

        private readonly List<Zapato> _carrito = new();
        private Zapato? _zapatoSeleccionado;
        private bool _mostrandoVentasDia = false;

        private long _ultimoClicMs = 0;

        public FrmVentas(ServicioVentas servicioVentas, ServicioCatalogo servicioCatalogo)
        {
            _servicioVentas = servicioVentas;
            _servicioCatalogo = servicioCatalogo;
            InitializeComponent();
        }

        private void BtnCobrar_Click(object? sender, EventArgs e)
        {
            long ahora = Environment.TickCount64;
            if (ahora - _ultimoClicMs < 500) // Ignora clics en menos de 500 ms
                return;

            _ultimoClicMs = ahora;

            try
            {

                var venta = new Venta
                {
                    CantidadTotalPares = _carrito.Count,
                    TotalVenta = _carrito.Sum(z => z.PrecioVenta),
                    GananciaTotal = _carrito.Sum(z => z.PrecioVenta - z.PrecioCompra),
                    Detalles = _carrito.Select(z => new VentaDetalle
                    {
                        ZapatoId = z.Id,
                        CodigoReferencia = z.CodigoMarca,
                        TallaVendida = z.TallaMx,
                        CantidadPares = z.Stock,
                        PrecioCompraUnitario = z.PrecioCompra,
                        PrecioVentaUnitario = z.PrecioVenta,
                        Subtotal = z.PrecioVenta * z.Stock,
                        Ganancia = (z.PrecioVenta - z.PrecioCompra) * z.Stock
                    }).ToList()
                };

                using var frmPago = new FrmPago(venta.TotalVenta);
                if (frmPago.ShowDialog(this) != DialogResult.OK)
                    return;

                venta.PagoCliente = frmPago.PagoCliente;
                venta.CambioCliente = frmPago.CambioCliente;
                venta.MetodoPago = frmPago.MetodoPagoSeleccionado;

                _servicioVentas.RegistrarVenta(venta);
                foreach (var item in _carrito)
                {
                    Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(item.CodigoBarras);
                    zapato!.Stock -= item.Stock;
                    _servicioCatalogo.ActualizarZapato(zapato);
                }

            }catch(ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error al cobrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblSeleccionado.Text = "Seleccionado: Ninguno";
            _carrito.Clear();
            RefrescarCarrito();
        }

        private void BtnBorrarFila_Click(object? sender, EventArgs e)
        {
            if (gridCarrito.CurrentRow != null && gridCarrito.CurrentRow.DataBoundItem is Zapato zapato)
            {
                var result = MessageBox.Show($"Se eliminará del carrito el calzado: {zapato.Marca} | Cód: {zapato.CodigoMarca} | MX {zapato.TallaMx} | Stock: {zapato.Stock} | ${zapato.PrecioVenta:F2}",
                    "Eliminar del carrito", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

                if (result == DialogResult.OK)
                {
                    _carrito.Remove(zapato);
                    RefrescarCarrito();
                }
                btnCobrar.Enabled = _carrito.Count > 0;
            }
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
            try
            {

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
            }catch(ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            btnCobrar.Enabled = true;
            coincidencias[0].Stock = 1;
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
            btnBorrarFila.Visible = true;
            _mostrandoVentasDia = false;
            btnAlternarVista.Text = "Ver ventas del día";
            btnCobrar.Enabled = _carrito.Count > 0;
            ConfigurarGridParaVentaZapatos();
            RefrescarCarrito();
        }

        private void MostrarVistaVentasDia()
        {
            btnBorrarFila.Visible = false;
            _mostrandoVentasDia = true;
            btnAlternarVista.Text = "Agregar venta";
            btnCobrar.Enabled = false;

            List<Venta> ventas = _servicioVentas.ObtenerVentasDia();
            ConfigurarGridParaVentasDia();
            gridCarrito.DataSource = null;
            gridCarrito.DataSource = ventas;

            decimal efectivoCaja = ventas
                .Where(v => v.MetodoPago == MetodoPago.Efectivo)
                .Sum(v => v.TotalVenta);

            decimal totalTarjeta = ventas
                .Where(v => v.MetodoPago == MetodoPago.Tarjeta)
                .Sum(v => v.TotalVenta);

            decimal gananciaDia = ventas.Sum(v => v.GananciaTotal);

            lblResumen.Text = $"Caja: ${efectivoCaja:F2}  |  Tarjeta: ${totalTarjeta:F2}  |  Ganancia: ${gananciaDia:F2}";
        }
        private void RefrescarCarrito()
        {
            gridCarrito.DataSource = null;
            gridCarrito.DataSource = _carrito.ToList();
            ActualizarResumenCarrito();
        }

        private void ActualizarResumenCarrito()
        {
            int pares = _carrito.Sum(z => z.Stock);
            decimal total = _carrito.Sum(z => z.PrecioVenta * z.Stock);
            decimal ganancia = _carrito.Sum(z => (z.PrecioVenta - z.PrecioCompra) * z.Stock);
            lblResumen.Text = $"Carrito — Pares: {pares}  |  Total: ${total:F2}  |  Ganancia: ${ganancia:F2}";
        }

        private void ConfigurarGridParaVentaZapatos()
        {
            gridCarrito.CurrentCellDirtyStateChanged -= GridCarrito_CurrentCellDirtyStateChanged;
            gridCarrito.CellEndEdit -= GridCarrito_CellEndEdit;

            gridCarrito.ReadOnly = false;
            gridCarrito.AutoGenerateColumns = false;
            gridCarrito.Columns.Clear();

            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Zapato.Marca),
                HeaderText = "Marca",
                ReadOnly = true
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Zapato.Color),
                HeaderText = "Color",
                ReadOnly = true
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Zapato.TallaMx),
                HeaderText = "Talla",
                ReadOnly = true
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Zapato.PrecioVenta),
                HeaderText = "Precio Venta",
                ReadOnly = true,
                DefaultCellStyle = { Format = "$#,##0.00" }
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Zapato.Stock),
                HeaderText = "Cantidad",
                ReadOnly = false
            });

            gridCarrito.CurrentCellDirtyStateChanged += GridCarrito_CurrentCellDirtyStateChanged;
            gridCarrito.CellEndEdit += GridCarrito_CellEndEdit;
            gridCarrito.DataError += GridCarritoStockVoid;
        }

        private void ConfigurarGridParaVentasDia()
        {
            gridCarrito.CurrentCellDirtyStateChanged -= GridCarrito_CurrentCellDirtyStateChanged;
            gridCarrito.CellEndEdit -= GridCarrito_CellEndEdit;

            gridCarrito.ReadOnly = true;
            gridCarrito.AutoGenerateColumns = false;
            gridCarrito.Columns.Clear();

            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Venta.FechaHora),
                HeaderText = "Fecha y Hora",
                DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Venta.CantidadTotalPares),
                HeaderText = "Pares"
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Venta.TotalVenta),
                HeaderText = "Total",
                DefaultCellStyle = { Format = "$#,##0.00" }
            });
            gridCarrito.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Venta.MetodoPago),
                HeaderText = "Método de Pago"
            });
        }

        private void GridCarrito_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (gridCarrito.IsCurrentCellDirty)
            {
                gridCarrito.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void GridCarritoStockVoid(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            if (e.RowIndex >= 0 && gridCarrito.Rows[e.RowIndex].DataBoundItem is Zapato zapato)
            {
                zapato.Stock = 1;
                gridCarrito.RefreshEdit();
                ActualizarResumenCarrito();
            }
        }

        private void GridCarrito_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (_mostrandoVentasDia || e.RowIndex < 0)
                return;

            if (gridCarrito.Rows[e.RowIndex].DataBoundItem is not Zapato zapato)
                return;

            if (zapato.Stock <= 0)
            {
                MessageBox.Show("La cantidad debe ser al menos 1 par.", "Cantidad inválida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                zapato.Stock = 1;
            }

            ActualizarResumenCarrito();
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