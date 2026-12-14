using System;
using System.Globalization;
using System.Windows.Forms;
using Entidades;

namespace UI.Forms
{
    public partial class FrmPago : Form
    {
        private readonly decimal _totalVenta;

        public decimal PagoCliente { get; private set; }
        public decimal CambioCliente { get; private set; }
        public MetodoPago MetodoPagoSeleccionado { get; private set; } = MetodoPago.Efectivo;

        public FrmPago(decimal totalVenta)
        {
            _totalVenta = totalVenta;
            InitializeComponent();
            ConfigurarControles();
        }

        private void ConfigurarControles()
        {
            lblTotal.Text = $"Total a pagar: ${_totalVenta:N2}";
            lblCambio.Text = "Cambio: $0.00";
            rdoEfectivo.Checked = true;
            txtMonto.Text = _totalVenta.ToString("0.00", CultureInfo.InvariantCulture);
            txtMonto.SelectAll();
            txtMonto.Focus();
        }

        private void MetodoPago_CheckedChanged(object? sender, EventArgs e)
        {
            if (rdoTarjeta.Checked)
            {
                txtMonto.Enabled = false;
                txtMonto.Text = _totalVenta.ToString("0.00", CultureInfo.InvariantCulture);
                lblCambio.Text = "Cambio: $0.00";
            }
            else
            {
                txtMonto.Enabled = true;
                txtMonto.SelectAll();
                txtMonto.Focus();
                RecalcularCambio();
            }
        }

        private void TxtMonto_TextChanged(object? sender, EventArgs e)
        {
            if (rdoEfectivo.Checked)
            {
                RecalcularCambio();
            }
        }

        private void RecalcularCambio()
        {
            if (!TryLeerMonto(out decimal monto))
            {
                lblCambio.Text = "Cambio: $0.00";
                return;
            }

            decimal cambio = monto >= _totalVenta ? monto - _totalVenta : 0m;
            lblCambio.Text = $"Cambio: ${cambio:N2}";
        }

        private void BtnConfirmar_Click(object? sender, EventArgs e)
        {
            if (rdoTarjeta.Checked)
            {
                PagoCliente = _totalVenta;
                CambioCliente = 0m;
                MetodoPagoSeleccionado = MetodoPago.Tarjeta;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (!TryLeerMonto(out decimal monto) || monto < _totalVenta)
            {
                MessageBox.Show("Ingresa un monto en efectivo igual o mayor al total.",
                    "Pago insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.SelectAll();
                txtMonto.Focus();
                return;
            }

            PagoCliente = monto;
            CambioCliente = monto - _totalVenta;
            MetodoPagoSeleccionado = MetodoPago.Efectivo;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool TryLeerMonto(out decimal monto)
        {
            string texto = txtMonto.Text.Trim().Replace(',', '.');
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out monto);
        }
    }
}