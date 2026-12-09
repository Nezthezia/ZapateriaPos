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

        public FrmInventario(ServicioInventario servicioInventario, ServicioCatalogo servicioCatalogo)
        {
            _servicioInventario = servicioInventario;
            _servicioCatalogo = servicioCatalogo;
            InitializeComponent();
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

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoMarca.Text) || string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                MessageBox.Show("Captura al menos el código de marca y la marca.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
            
            CargarInventario();

            // Pendiente: construir entidad Zapato (MX/EU/UE, precios, stock) y guardar con el servicio
            MessageBox.Show("Formulario listo para conectar con el servicio de inventario.", "Inventario",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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