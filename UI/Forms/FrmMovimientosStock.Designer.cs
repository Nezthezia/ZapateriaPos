namespace UI
{
    partial class FrmMovimientosStock
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlRegistro;
        private TextBox txtCodigoZapato;
        private ComboBox cmbTipoMovimiento;
        private NumericUpDown nudCantidad;
        private TextBox txtMotivo;
        private Button btnRegistrarMovimiento;

        private Panel pnlFiltros;
        private TextBox txtBuscarMovimiento;
        private ComboBox cmbFiltroTipo;
        private DataGridView gridMovimientos;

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
            this.pnlRegistro = new Panel();
            this.txtCodigoZapato = new TextBox();
            this.cmbTipoMovimiento = new ComboBox();
            this.nudCantidad = new NumericUpDown();
            this.txtMotivo = new TextBox();
            this.btnRegistrarMovimiento = new Button();

            this.pnlFiltros = new Panel();
            this.txtBuscarMovimiento = new TextBox();
            this.cmbFiltroTipo = new ComboBox();
            this.gridMovimientos = new DataGridView();

            this.pnlRegistro.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).BeginInit();
            this.SuspendLayout();

            // pnlRegistro (arriba: registrar entrada o ajuste manual)
            this.pnlRegistro.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.pnlRegistro.Dock = DockStyle.Top;
            this.pnlRegistro.Height = 64;
            this.pnlRegistro.Padding = new Padding(10);

            this.txtCodigoZapato.Location = new System.Drawing.Point(10, 18);
            this.txtCodigoZapato.PlaceholderText = "Código marca o barras";
            this.txtCodigoZapato.Size = new System.Drawing.Size(165, 23);

            this.cmbTipoMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTipoMovimiento.Items.AddRange(new object[] { "Entrada", "Salida", "Ajuste", "Traspaso" });
            this.cmbTipoMovimiento.Location = new System.Drawing.Point(183, 18);
            this.cmbTipoMovimiento.SelectedIndex = 0;
            this.cmbTipoMovimiento.Size = new System.Drawing.Size(115, 23);

            this.nudCantidad.Location = new System.Drawing.Point(306, 18);
            this.nudCantidad.Maximum = 100000;
            this.nudCantidad.Minimum = 1;
            this.nudCantidad.Size = new System.Drawing.Size(75, 23);
            this.nudCantidad.Value = 1;

            this.txtMotivo.Location = new System.Drawing.Point(389, 18);
            this.txtMotivo.PlaceholderText = "Motivo / Nota (ej. Resurtido proveedor, merma...)";
            this.txtMotivo.Size = new System.Drawing.Size(240, 23);

            this.btnRegistrarMovimiento.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnRegistrarMovimiento.FlatStyle = FlatStyle.Flat;
            this.btnRegistrarMovimiento.ForeColor = System.Drawing.Color.White;
            this.btnRegistrarMovimiento.Location = new System.Drawing.Point(637, 14);
            this.btnRegistrarMovimiento.Size = new System.Drawing.Size(145, 32);
            this.btnRegistrarMovimiento.Text = "Registrar movimiento";
            this.btnRegistrarMovimiento.UseVisualStyleBackColor = false;

            this.pnlRegistro.Controls.Add(this.txtCodigoZapato);
            this.pnlRegistro.Controls.Add(this.cmbTipoMovimiento);
            this.pnlRegistro.Controls.Add(this.nudCantidad);
            this.pnlRegistro.Controls.Add(this.txtMotivo);
            this.pnlRegistro.Controls.Add(this.btnRegistrarMovimiento);

            // pnlFiltros (búsqueda sobre el Kardex)
            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.pnlFiltros.Dock = DockStyle.Top;
            this.pnlFiltros.Height = 42;
            this.pnlFiltros.Padding = new Padding(10, 8, 10, 6);

            this.cmbFiltroTipo.Dock = DockStyle.Right;
            this.cmbFiltroTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFiltroTipo.Items.AddRange(new object[] { "Todos", "Entrada", "Salida", "Ajuste", "Traspaso" });
            this.cmbFiltroTipo.SelectedIndex = 0;
            this.cmbFiltroTipo.Width = 130;

            this.txtBuscarMovimiento.Dock = DockStyle.Fill;
            this.txtBuscarMovimiento.PlaceholderText = "Filtrar movimientos por código, marca, talla o nota...";

            this.pnlFiltros.Controls.Add(this.txtBuscarMovimiento);
            this.pnlFiltros.Controls.Add(this.cmbFiltroTipo);

            // gridMovimientos (Kardex)
            this.gridMovimientos.AllowUserToAddRows = false;
            this.gridMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMovimientos.Dock = DockStyle.Fill;
            this.gridMovimientos.ReadOnly = true;
            this.gridMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FrmMovimientosStock
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "FrmMovimientosStock";
            this.Text = "Movimientos de Stock";

            this.Controls.Add(this.gridMovimientos);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlRegistro);

            this.Load += new System.EventHandler(this.FrmMovimientosStock_Load);
            this.btnRegistrarMovimiento.Click += new System.EventHandler(this.BtnRegistrarMovimiento_Click);
            this.txtBuscarMovimiento.TextChanged += new System.EventHandler(this.Filtros_Changed);
            this.cmbFiltroTipo.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);

            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).EndInit();
            this.pnlRegistro.ResumeLayout(false);
            this.pnlRegistro.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}