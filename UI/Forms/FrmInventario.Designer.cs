namespace UI
{
    partial class FrmInventario
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlFormulario;
        private TextBox txtCodigoMarca;
        private TextBox txtCodigoBarras;
        private TextBox txtMarca;
        private TextBox txtColor;
        private TextBox txtTallaMx;
        private TextBox txtTallaEu;
        private TextBox txtTallaUe;
        private TextBox txtPrecioCompra;
        private TextBox txtPrecioVenta;
        private NumericUpDown nudStock;
        // En la declaración de campos de la clase:
        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnBuscar;
        private Button btnBorrar;
        private DataGridView gridInventario;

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
            this.pnlFormulario = new Panel();
            this.txtCodigoMarca = new TextBox();
            this.txtCodigoBarras = new TextBox();
            this.txtMarca = new TextBox();
            this.txtColor = new TextBox();
            this.txtTallaMx = new TextBox();
            this.txtTallaEu = new TextBox();
            this.txtTallaUe = new TextBox();
            this.txtPrecioCompra = new TextBox();
            this.txtPrecioVenta = new TextBox();
            this.nudStock = new NumericUpDown();
            this.btnGuardar = new Button();
            this.btnLimpiar = new Button();
            this.btnBuscar = new Button();
            this.btnBorrar = new Button();
            this.gridInventario = new DataGridView();

            this.pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridInventario)).BeginInit();
            this.SuspendLayout();

            // pnlFormulario (arriba)
            this.pnlFormulario.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.pnlFormulario.Dock = DockStyle.Top;
            this.pnlFormulario.Height = 125;
            this.pnlFormulario.Padding = new Padding(10);

            ConfigurarCampo(this.txtCodigoMarca, "Código marca", 10, 12, 125);
            ConfigurarCampo(this.txtCodigoBarras, "Código barras", 143, 12, 135);
            ConfigurarCampo(this.txtMarca, "Marca", 286, 12, 135);
            ConfigurarCampo(this.txtColor, "Color", 429, 12, 120);

            ConfigurarCampo(this.txtTallaMx, "Talla MX", 10, 56, 80);
            ConfigurarCampo(this.txtTallaEu, "Talla EU", 98, 56, 80);
            ConfigurarCampo(this.txtTallaUe, "Talla UE", 186, 56, 80);
            ConfigurarCampo(this.txtPrecioCompra, "Precio compra", 274, 56, 105);
            ConfigurarCampo(this.txtPrecioVenta, "Precio venta", 387, 56, 105);

            this.nudStock.Location = new System.Drawing.Point(500, 56);
            this.nudStock.Maximum = 100000;
            this.nudStock.Minimum = 0;
            this.nudStock.Size = new System.Drawing.Size(75, 23);

            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(590, 10);
            this.btnGuardar.Size = new System.Drawing.Size(115, 30);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;

            this.btnLimpiar.Location = new System.Drawing.Point(725, 10);
            this.btnLimpiar.Size = new System.Drawing.Size(115, 26);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;

            this.btnBuscar.Location = new System.Drawing.Point(590, 46);
            this.btnBuscar.Size = new System.Drawing.Size(115, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;

            this.btnBorrar.Location = new System.Drawing.Point(725, 46);
            this.btnBorrar.Size = new System.Drawing.Size(115, 26);
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = true;
            this.btnBorrar.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnBorrar.FlatStyle = FlatStyle.Flat;

            this.pnlFormulario.Controls.Add(this.txtCodigoMarca);
            this.pnlFormulario.Controls.Add(this.txtCodigoBarras);
            this.pnlFormulario.Controls.Add(this.txtMarca);
            this.pnlFormulario.Controls.Add(this.txtColor);
            this.pnlFormulario.Controls.Add(this.txtTallaMx);
            this.pnlFormulario.Controls.Add(this.txtTallaEu);
            this.pnlFormulario.Controls.Add(this.txtTallaUe);
            this.pnlFormulario.Controls.Add(this.txtPrecioCompra);
            this.pnlFormulario.Controls.Add(this.txtPrecioVenta);
            this.pnlFormulario.Controls.Add(this.nudStock);
            this.pnlFormulario.Controls.Add(this.btnGuardar);
            this.pnlFormulario.Controls.Add(this.btnLimpiar);
            this.pnlFormulario.Controls.Add(this.btnBuscar);
            this.pnlFormulario.Controls.Add(this.btnBorrar);

            // gridInventario
            this.gridInventario.AllowUserToAddRows = false;
            this.gridInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridInventario.Dock = DockStyle.Fill;
            this.gridInventario.ReadOnly = true;
            this.gridInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FrmInventario
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "FrmInventario";
            this.Text = "Inventario y Calzado";

            this.Controls.Add(this.gridInventario);
            this.Controls.Add(this.pnlFormulario);

            this.Load += new System.EventHandler(this.FrmInventario_Load);
            this.btnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            this.btnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            this.btnBorrar.Click += new System.EventHandler(this.BtnBorrar_Click);
            this.gridInventario.CellDoubleClick += new DataGridViewCellEventHandler(this.GridInventario_CellDoubleClick);

            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridInventario)).EndInit();
            this.pnlFormulario.ResumeLayout(false);
            this.pnlFormulario.PerformLayout();
            this.ResumeLayout(false);
        }
        private static void ConfigurarCampo(TextBox txt, string placeholder, int x, int y, int ancho)
        {
            txt.Location = new System.Drawing.Point(x, y);
            txt.PlaceholderText = placeholder;
            txt.Size = new System.Drawing.Size(ancho, 23);
        }
    }
}