namespace UI
{
    partial class FrmReportesExcel
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlControles;
        private Label lblDesde;
        private DateTimePicker dtpDesde;
        private Label lblHasta;
        private DateTimePicker dtpHasta;
        private Button btnPrevisualizarVentas;
        private Button btnExportarVentas;
        private Button btnExportarStock;
        private DataGridView gridVistaPrevia;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlControles = new Panel();
            this.lblDesde = new Label();
            this.dtpDesde = new DateTimePicker();
            this.lblHasta = new Label();
            this.dtpHasta = new DateTimePicker();
            this.btnPrevisualizarVentas = new Button();
            this.btnExportarVentas = new Button();
            this.btnExportarStock = new Button();
            this.gridVistaPrevia = new DataGridView();

            this.pnlControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVistaPrevia)).BeginInit();
            this.SuspendLayout();

            // pnlControles (arriba)
            this.pnlControles.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.pnlControles.Dock = DockStyle.Top;
            this.pnlControles.Height = 68;
            this.pnlControles.Padding = new Padding(10);

            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(10, 22);
            this.lblDesde.Text = "Desde:";

            this.dtpDesde.Format = DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(58, 18);
            this.dtpDesde.Size = new System.Drawing.Size(110, 23);

            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(178, 22);
            this.lblHasta.Text = "Hasta:";

            this.dtpHasta.Format = DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(224, 18);
            this.dtpHasta.Size = new System.Drawing.Size(110, 23);

            this.btnPrevisualizarVentas.Location = new System.Drawing.Point(346, 14);
            this.btnPrevisualizarVentas.Size = new System.Drawing.Size(120, 32);
            this.btnPrevisualizarVentas.Text = "Vista previa";
            this.btnPrevisualizarVentas.UseVisualStyleBackColor = true;

            this.btnExportarVentas.BackColor = System.Drawing.Color.FromArgb(33, 115, 70);
            this.btnExportarVentas.FlatStyle = FlatStyle.Flat;
            this.btnExportarVentas.ForeColor = System.Drawing.Color.White;
            this.btnExportarVentas.Location = new System.Drawing.Point(474, 14);
            this.btnExportarVentas.Size = new System.Drawing.Size(150, 32);
            this.btnExportarVentas.Text = "Exportar Ventas (.xlsx)";
            this.btnExportarVentas.UseVisualStyleBackColor = false;

            this.btnExportarStock.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnExportarStock.FlatStyle = FlatStyle.Flat;
            this.btnExportarStock.ForeColor = System.Drawing.Color.White;
            this.btnExportarStock.Location = new System.Drawing.Point(632, 14);
            this.btnExportarStock.Size = new System.Drawing.Size(150, 32);
            this.btnExportarStock.Text = "Exportar Stock (.xlsx)";
            this.btnExportarStock.UseVisualStyleBackColor = false;

            this.pnlControles.Controls.Add(this.lblDesde);
            this.pnlControles.Controls.Add(this.dtpDesde);
            this.pnlControles.Controls.Add(this.lblHasta);
            this.pnlControles.Controls.Add(this.dtpHasta);
            this.pnlControles.Controls.Add(this.btnPrevisualizarVentas);
            this.pnlControles.Controls.Add(this.btnExportarVentas);
            this.pnlControles.Controls.Add(this.btnExportarStock);

            // gridVistaPrevia
            this.gridVistaPrevia.AllowUserToAddRows = false;
            this.gridVistaPrevia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridVistaPrevia.Dock = DockStyle.Fill;
            this.gridVistaPrevia.ReadOnly = true;
            this.gridVistaPrevia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FrmReportesExcel
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "FrmReportesExcel";
            this.Text = "Reportes Excel";

            this.Controls.Add(this.gridVistaPrevia);
            this.Controls.Add(this.pnlControles);

            this.Load += new System.EventHandler(this.FrmReportesExcel_Load);
            this.btnPrevisualizarVentas.Click += new System.EventHandler(this.BtnPrevisualizarVentas_Click);
            this.btnExportarVentas.Click += new System.EventHandler(this.BtnExportarVentas_Click);
            this.btnExportarStock.Click += new System.EventHandler(this.BtnExportarStock_Click);

            this.pnlControles.ResumeLayout(false);
            this.pnlControles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVistaPrevia)).EndInit();
            this.ResumeLayout(false);
        }
    }
}