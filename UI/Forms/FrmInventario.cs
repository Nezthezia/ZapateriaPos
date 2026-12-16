using System;
using System.Windows.Forms;
using Modulos.Inventario;
using Modulos.Catalogo;
using Entidades;

namespace UI
{
    public partial class FrmInventario : Form
    {
        // Aquí luego inyectarás tu servicio de catálogo/inventario (ej. ServicioCatalogo / ServicioInventario)
        private readonly  ServicioInventario _servicioInventario;
        private readonly ServicioCatalogo _servicioCatalogo;
        private const string CodigoBarrasColumnIndex = "CodigoBarras"; // Índice de la columna de código de barras en el DataGridView
        bool isEditing = false; // Variable para controlar el modo de edición
        int idZapatoEnEdicion = -1; // Variable para almacenar el ID del calzado en edición

        public FrmInventario(ServicioInventario servicioInventario, ServicioCatalogo servicioCatalogo)
        {
            _servicioInventario = servicioInventario;
            _servicioCatalogo = servicioCatalogo;
            this.VisibleChanged += FrmInventario_VisibleChanged;
            InitializeComponent();
        }
        
        private void FrmInventario_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible)
            {
                CargarInventario();
            }
        }

        private void FrmInventario_Load(object? sender, EventArgs e)
        {
            LimpiarCampos();
            CargarInventario();
        }

        private void CargarInventario()
        {
            gridInventario.DataSource = null;
            gridInventario.DataSource = _servicioCatalogo.ObtenerZapatos();
        }

        private void BtnBorrar_Click(object? sender, EventArgs e)
        {
            if (gridInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona un calzado para borrar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var selectedRow = gridInventario.SelectedRows[0];
            string codigoBarras = selectedRow.Cells[CodigoBarrasColumnIndex].Value.ToString();
            Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(codigoBarras);
            if (zapato == null)
            {
                MessageBox.Show("No se encontró el calzado seleccionado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var confirmResult = MessageBox.Show($"¿Estás seguro de que deseas borrar el calzado con código de barras: {zapato.CodigoBarras}?",
                                     "Confirmar Borrado",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    _servicioInventario.BorrarZapato(zapato.Id);
                    MessageBox.Show("Calzado borrado correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarInventario();
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(ex.Message, "Error al borrar",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {

                if (isEditing)
                {
                    _servicioCatalogo.ActualizarZapato(new Zapato
                    {
                        Id = idZapatoEnEdicion,
                        CodigoMarca = txtCodigoMarca.Text,
                        CodigoBarras = txtCodigoBarras.Text,
                        Marca = txtMarca.Text,
                        Color = txtColor.Text,
                        TallaMx = txtTallaMx.Text,
                        TallaEu = txtTallaEu.Text,
                        TallaUe = txtTallaUe.Text,
                        PrecioCompra = decimal.Parse(txtPrecioCompra.Text),
                        PrecioVenta = decimal.Parse(txtPrecioVenta.Text),
                        Stock = (int)nudStock.Value
                    });
                    btnBuscar.Show();
                    btnLimpiar.Show();
                    isEditing = false; // Desactivar el modo de edición después de guardar
                    idZapatoEnEdicion = -1; // Reiniciar el ID del calzado en edición
                    LimpiarCampos();
                }
                else
                {
                    _servicioCatalogo.RegistrarZapato(new Zapato
                    {
                        CodigoMarca = txtCodigoMarca.Text,
                        CodigoBarras = txtCodigoBarras.Text,
                        Marca = txtMarca.Text,
                        Color = txtColor.Text,
                        TallaMx = txtTallaMx.Text,
                        TallaEu = txtTallaEu.Text,
                        TallaUe = txtTallaUe.Text,
                        PrecioCompra = decimal.Parse(txtPrecioCompra.Text),
                        PrecioVenta = decimal.Parse(txtPrecioVenta.Text),
                        Stock = (int)nudStock.Value
                    });
                }

                MessageBox.Show("Zapato guardado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error al guardar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CargarInventario();
            LimpiarCampos();
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
            CargarInventario();
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            string codigoBarras = txtCodigoBarras.Text.Trim();
            string codigoMarca = txtCodigoMarca.Text.Trim();
            string marca = txtMarca.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigoBarras) &&
                string.IsNullOrWhiteSpace(codigoMarca) &&
                string.IsNullOrWhiteSpace(marca))
            {
                CargarInventario();
                return;
            }

            List<Zapato> resultados = new();

            try
            {
                if (!string.IsNullOrWhiteSpace(codigoBarras))
                {
                    Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(codigoBarras);
                    if (zapato != null)
                    {
                        resultados.Add(zapato);
                    }
                }
                else if (!string.IsNullOrWhiteSpace(codigoMarca))
                {
                    resultados = _servicioCatalogo.ObtenerZapatosPorCodigoMarca(codigoMarca);
                }
                else if (!string.IsNullOrWhiteSpace(marca))
                {
                    resultados = _servicioCatalogo.ObtenerZapatosPorMarca(marca);
                }

                if (resultados.Count == 0)
                {
                    MessageBox.Show("No se encontraron resultados con el criterio ingresado.", "Búsqueda",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                gridInventario.DataSource = null;
                gridInventario.DataSource = resultados;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación de búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GridInventario_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex < 0 || isEditing)
                return;

            //Obtener por codigo barras
            string codigoBarras = gridInventario.Rows[e.RowIndex].Cells[CodigoBarrasColumnIndex].Value.ToString();
            Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(codigoBarras);
            if(zapato == null)
            {
                MessageBox.Show("No se encontró el calzado seleccionado.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            isEditing = true; // Activar el modo de edición
            idZapatoEnEdicion = zapato.Id; // Guardar el ID del calzado en edición

            txtCodigoMarca.Text = zapato.CodigoMarca;
            txtCodigoBarras.Text = zapato.CodigoBarras;
            txtMarca.Text = zapato.Marca;
            txtColor.Text = zapato.Color;
            txtTallaMx.Text = zapato.TallaMx;
            txtTallaEu.Text = zapato.TallaEu;
            txtTallaUe.Text = zapato.TallaUe;
            txtPrecioCompra.Text = zapato.PrecioCompra.ToString();
            txtPrecioVenta.Text = zapato.PrecioVenta.ToString();
            nudStock.Value = zapato.Stock;
            nudStock.Enabled = false;
            txtCodigoMarca.Focus();

            MessageBox.Show($"Modo edicion para zapato con código de barras: {zapato.CodigoBarras}", "Edición",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnBuscar.Hide();
            btnLimpiar.Hide();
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
            nudStock.Enabled = true;
            txtCodigoMarca.Focus();
        }
    }
}