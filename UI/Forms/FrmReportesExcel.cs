using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FrmReportesExcel : Form
    {
        // Aquí luego inyectarás ServicioExportacionExcel
        private readonly object? _servicioReportes;

        public FrmReportesExcel(object? servicioReportes = null)
        {
            _servicioReportes = servicioReportes;
            InitializeComponent();
        }

        private void FrmReportesExcel_Load(object? sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
        }

        private void BtnPrevisualizarVentas_Click(object? sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Pendiente: consultar ventas del rango [dtpDesde..dtpHasta] y asignarlas a gridVistaPrevia.DataSource
            MessageBox.Show("Vista previa lista para conectar con ServicioExportacionExcel / ServicioVentas.", "Reportes Excel",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExportarVentas_Click(object? sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la fecha final.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialogo = new SaveFileDialog
            {
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx",
                FileName = $"Ventas_{dtpDesde.Value:yyyyMMdd}_{dtpHasta.Value:yyyyMMdd}.xlsx"
            };

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                // Pendiente: llamar a ServicioExportacionExcel.ExportarVentas(dialogo.FileName, dtpDesde.Value, dtpHasta.Value)
                MessageBox.Show($"Ruta seleccionada para exportar ventas:\n{dialogo.FileName}", "Exportar Ventas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnExportarStock_Click(object? sender, EventArgs e)
        {
            using var dialogo = new SaveFileDialog
            {
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx",
                FileName = $"Inventario_Stock_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                // Pendiente: llamar a ServicioExportacionExcel.ExportarStock(dialogo.FileName)
                MessageBox.Show($"Ruta seleccionada para exportar stock:\n{dialogo.FileName}", "Exportar Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}