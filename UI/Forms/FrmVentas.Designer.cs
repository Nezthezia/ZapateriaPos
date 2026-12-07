namespace UI
{
    partial class FrmVentas
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtBuscar;
        private DataGridView gridCarrito;
        private Panel pnlInferior;
        private Label lblResumen;
        private Button btnCobrar;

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
            this.txtBuscar = new TextBox();
            this.gridCarrito = new DataGridView();
            this.pnlInferior = new Panel();
            this.lblResumen = new Label();
            this.btnCobrar = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.gridCarrito)).BeginInit();
            this.pnlInferior.SuspendLayout();
            this.SuspendLayout();

            // txtBuscar
            this.txtBuscar.Dock = DockStyle.Top;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtBuscar.PlaceholderText = "Escanear código de barras o buscar por código, marca, color o talla (MX/EU/UE)...";

            // gridCarrito
            this.gridCarrito.AllowUserToAddRows = false;
            this.gridCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCarrito.Dock = DockStyle.Fill;
            this.gridCarrito.ReadOnly = true;

            // pnlInferior
            this.pnlInferior.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.pnlInferior.Dock = DockStyle.Bottom;
            this.pnlInferior.Height = 56;
            this.pnlInferior.Padding = new Padding(10);

            // lblResumen
            this.lblResumen.AutoSize = true;
            this.lblResumen.Dock = DockStyle.Left;
            this.lblResumen.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResumen.Text = "Pares: 0  |  Total: $0.00  |  Ganancia: $0.00";

            // btnCobrar
            this.btnCobrar.Dock = DockStyle.Right;
            this.btnCobrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCobrar.Size = new System.Drawing.Size(150, 36);
            this.btnCobrar.Text = "Registrar venta";
            this.btnCobrar.UseVisualStyleBackColor = true;

            this.pnlInferior.Controls.Add(this.lblResumen);
            this.pnlInferior.Controls.Add(this.btnCobrar);

            // FrmVentas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "FrmVentas";
            this.Text = "Ventas";

            this.Controls.Add(this.gridCarrito);
            this.Controls.Add(this.pnlInferior);
            this.Controls.Add(this.txtBuscar);

            this.Load += new System.EventHandler(this.FrmVentas_Load);
            this.txtBuscar.KeyDown += new KeyEventHandler(this.TxtBuscar_KeyDown);
            this.btnCobrar.Click += new System.EventHandler(this.BtnCobrar_Click);

            ((System.ComponentModel.ISupportInitialize)(this.gridCarrito)).EndInit();
            this.pnlInferior.ResumeLayout(false);
            this.pnlInferior.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}