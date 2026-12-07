using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FrmMovimientosStock : Form
    {
        // Aquí luego inyectarás ServicioInventario
        private readonly object? _servicioInventario;

        public FrmMovimientosStock(object? servicioInventario = null)
        {
            _servicioInventario = servicioInventario;
            InitializeComponent();
        }

        private void FrmMovimientosStock_Load(object? sender, EventArgs e)
        {
            LimpiarCamposRegistro();
            // Pendiente: cargar historial de MovimientoStock desde ServicioInventario
        }

        private void BtnRegistrarMovimiento_Click(object? sender, EventArgs e)
        {
            string codigo = txtCodigoZapato.Text.Trim();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingresa el código de marca o código de barras del calzado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoZapato.Focus();
                return;
            }

            string tipo = cmbTipoMovimiento.SelectedItem?.ToString() ?? "Entrada";
            int cantidad = (int)nudCantidad.Value;
            string motivo = txtMotivo.Text.Trim();

            // Pendiente: llamar a ServicioInventario para actualizar stock y guardar MovimientoStock (SyncEstado = 0)
            _ = (tipo, cantidad, motivo);

            MessageBox.Show("Formulario listo para conectar con ServicioInventario.", "Movimientos de Stock",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCamposRegistro();
        }

        private void Filtros_Changed(object? sender, EventArgs e)
        {
            string texto = txtBuscarMovimiento.Text.Trim();
            string tipoFiltro = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";

            // Pendiente: filtrar gridMovimientos con ServicioInventario
            _ = (texto, tipoFiltro);
        }

        private void LimpiarCamposRegistro()
        {
            txtCodigoZapato.Clear();
            cmbTipoMovimiento.SelectedIndex = 0;
            nudCantidad.Value = 1;
            txtMotivo.Clear();
            txtCodigoZapato.Focus();
        }
    }
}