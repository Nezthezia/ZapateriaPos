using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FrmInventario : Form
    {
        // Aquí luego inyectarás tu servicio de catálogo/inventario (ej. ServicioCatalogo / ServicioInventario)
        private readonly object? _servicioInventario;

        public FrmInventario(object? servicioInventario = null)
        {
            _servicioInventario = servicioInventario;
            InitializeComponent();
        }

        private void FrmInventario_Load(object? sender, EventArgs e)
        {
            LimpiarCampos();
            // Pendiente: cargar lista de zapatos desde el servicio/repositorio
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoMarca.Text) || string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Captura al menos el código de marca y la marca.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Pendiente: construir entidad Zapato (MX/EU/UE, precios, stock) y guardar con el servicio
            MessageBox.Show("Formulario listo para conectar con el servicio de inventario.", "Inventario",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void TxtBuscar_TextChanged(object? sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            // Pendiente: filtrar gridInventario por código, marca, color o talla
            _ = filtro;
        }

        private void GridInventario_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Pendiente: cargar el calzado seleccionado en los campos para editarlo
        }

        private void LimpiarCampos()
        {
            txtCodigoMarca.Clear();
            txtCodigoBarras.Clear();
            txtMarca.Clear();
            txtColor.Clear();
            txtTallaMx.Clear();
            txtTallaEu.Clear();
            txtTallaUe.Clear();
            txtPrecioCompra.Clear();
            txtPrecioVenta.Clear();
            nudStock.Value = 0;
            txtCodigoMarca.Focus();
        }
    }
}