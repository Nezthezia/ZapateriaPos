using Entidades;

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
        private ComboBox cmbCriterioBusqueda;
        private Button btnBuscarMovimiento;
        private Panel pnlPaginacion;
        private Button btnPaginaAnterior;
        private Button btnPaginaSiguiente;
        private TextBox txtPagina;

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
            this.cmbCriterioBusqueda = new ComboBox();
            this.btnBuscarMovimiento = new Button();

            this.pnlPaginacion = new Panel();
            this.btnPaginaAnterior = new Button();
            this.btnPaginaSiguiente = new Button();
            this.txtPagina = new TextBox();

            this.pnlPaginacion.SuspendLayout();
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
            this.txtCodigoZapato.PlaceholderText = "Código de barras";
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
            this.txtMotivo.MaxLength = 120;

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

            this.txtBuscarMovimiento.Dock = DockStyle.Top;
            this.txtBuscarMovimiento.Size = new System.Drawing.Size(300, 32);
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

            //btnBuscarMovimiento
            this.btnBuscarMovimiento.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnBuscarMovimiento.Dock = DockStyle.Right;
            this.btnBuscarMovimiento.FlatStyle = FlatStyle.Flat;
            this.btnBuscarMovimiento.ForeColor = System.Drawing.Color.White;
            this.btnBuscarMovimiento.Text = "Buscar";
            this.btnBuscarMovimiento.UseVisualStyleBackColor = false;
            this.btnBuscarMovimiento.Width = 95;

            //cmbCriterioBusqueda
            this.cmbCriterioBusqueda.Dock = DockStyle.Right;
            this.cmbCriterioBusqueda.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCriterioBusqueda.Items.AddRange(new object[]
            {
            "ID Movimiento",
            "Marca",
            "Talla",
            "Código de barras",
            "Código del calzado",
            "ID del zapato"
            });
            this.cmbCriterioBusqueda.SelectedIndex = 0;
            this.cmbCriterioBusqueda.Width = 155;

            this.txtBuscarMovimiento.Dock = DockStyle.Fill;
            this.txtBuscarMovimiento.PlaceholderText = "Escribe el valor a buscar...";

            // pnlPaginacion
            this.pnlPaginacion.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.pnlPaginacion.Dock = DockStyle.Bottom;
            this.pnlPaginacion.Height = 40;
            this.pnlPaginacion.Padding = new Padding(10, 6, 10, 6);

            // btnPaginaAnterior
            this.btnPaginaAnterior.Dock = DockStyle.Left;
            this.btnPaginaAnterior.Size = new System.Drawing.Size(110, 28);
            this.btnPaginaAnterior.Text = "Anterior";
            this.btnPaginaAnterior.UseVisualStyleBackColor = true;

            // btnPaginaSiguiente
            this.btnPaginaSiguiente.Dock = DockStyle.Left;
            this.btnPaginaSiguiente.Size = new System.Drawing.Size(110, 28);
            this.btnPaginaSiguiente.Text = "Siguiente";
            this.btnPaginaSiguiente.UseVisualStyleBackColor = true;

            // txtPagina
            this.txtPagina.Dock = DockStyle.Left;
            this.txtPagina.Size = new System.Drawing.Size(100, 28);
            this.txtPagina.PlaceholderText = "0";
            this.txtPagina.Enabled = false;
            this.txtPagina.TextAlign = HorizontalAlignment.Center;
            this.txtPagina.BackColor = Color.White;
            this.txtPagina.ForeColor = Color.Black;
            this.txtPagina.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            this.pnlPaginacion.Controls.Add(this.txtPagina);
            this.pnlPaginacion.Controls.Add(this.btnPaginaSiguiente);
            this.pnlPaginacion.Controls.Add(this.btnPaginaAnterior);

            this.Controls.Add(this.gridMovimientos);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlRegistro);
            this.Controls.Add(this.gridMovimientos);
            this.Controls.Add(this.pnlPaginacion);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlRegistro);
            this.pnlFiltros.Controls.Add(this.txtBuscarMovimiento);
            this.pnlFiltros.Controls.Add(this.cmbCriterioBusqueda);
            this.pnlFiltros.Controls.Add(this.btnBuscarMovimiento);

            this.Load += new System.EventHandler(this.FrmMovimientosStock_Load);
            this.btnRegistrarMovimiento.Click += new System.EventHandler(this.BtnRegistrarMovimiento_Click);
            //this.txtBuscarMovimiento.TextChanged += new System.EventHandler(this.Filtros_Changed);
            this.cmbFiltroTipo.SelectedIndexChanged += new System.EventHandler(this.Filtros_Changed);
            this.btnBuscarMovimiento.Click += new System.EventHandler(this.BtnBuscarMovimiento_Click);
            this.btnPaginaAnterior.Click += new System.EventHandler(this.BtnPaginaAnterior_Click);
            this.btnPaginaSiguiente.Click += new System.EventHandler(this.BtnPaginaSiguiente_Click);

            ConfigurarGridMovimientos();
            this.pnlPaginacion.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMovimientos)).EndInit();
            this.pnlRegistro.ResumeLayout(false);
            this.pnlRegistro.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.ResumeLayout(false);
        }

        private void ConfigurarGridMovimientos()
        {
            gridMovimientos.AutoGenerateColumns = false;
            gridMovimientos.Columns.Clear();
            gridMovimientos.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            gridMovimientos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;

            gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MovimientoStock.Id),
                HeaderText = "ID",
                FillWeight = 55
            });

            gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MovimientoStock.ZapatoId),
                HeaderText = "Zapato ID",
                FillWeight = 75
            });

            gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MovimientoStock.TipoMovimiento),
                HeaderText = "Tipo",
                FillWeight = 85
            });

            gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MovimientoStock.Cantidad),
                HeaderText = "Cantidad",
                FillWeight = 75
            });

            gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MovimientoStock.Motivo),
                HeaderText = "Motivo",
                FillWeight = 240
            });

            gridMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(MovimientoStock.FechaHora),
                HeaderText = "Fecha y Hora",
                FillWeight = 120,
                DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" }
            });
        }
    }
}