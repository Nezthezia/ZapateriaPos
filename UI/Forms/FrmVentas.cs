using System;
using System.Windows.Forms;
using Modulos.Ventas;

namespace UI
{
    public partial class FrmVentas : Form
    {
        private readonly ServicioVentas _servicioVentas;
        public FrmVentas(ServicioVentas servicioVentas)
        {
            InitializeComponent();
            _servicioVentas = servicioVentas;
        }

        private void FrmVentas_Load(object? sender, EventArgs e)
        {
            lblResumen.Text = "Pares: 0  |  Total: $0.00  |  Ganancia: $0.00";
            txtBuscar.Focus();
        }

        private void TxtBuscar_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                string criterio = txtBuscar.Text.Trim();
                if (string.IsNullOrWhiteSpace(criterio))
                    return;
                // Pendiente: consultar calzado con ServicioCatalogo / Zapato
                txtBuscar.Clear();
            }
        }

        private void BtnCobrar_Click(object? sender, EventArgs e)
        {
            // Pendiente: registrar Venta, descontar stock y guardar MovimientoStock con ServicioVentas
            MessageBox.Show("Lógica de cobro pendiente de conectar con ServicioVentas.", "Ventas",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}