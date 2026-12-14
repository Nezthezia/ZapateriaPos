using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class FrmVentas
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSuperior;
        private TextBox txtCodigoBarras;
        private TextBox txtCodigoMarca;
        private TextBox txtMarca;
        private Button btnBuscar;
        private Button btnBorrarFila;
        private Button btnAlternarVista;
        private Label lblSeleccionado;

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
            pnlSuperior = new Panel();
            txtCodigoBarras = new TextBox();
            txtCodigoMarca = new TextBox();
            txtMarca = new TextBox();
            btnBuscar = new Button();
            btnBorrarFila = new Button();
            btnAlternarVista = new Button();
            lblSeleccionado = new Label();

            gridCarrito = new DataGridView();

            pnlInferior = new Panel();
            lblResumen = new Label();
            btnCobrar = new Button();

            pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCarrito).BeginInit();
            pnlInferior.SuspendLayout();
            SuspendLayout();

            // 
            // pnlSuperior
            // 
            pnlSuperior.BackColor = Color.FromArgb(235, 238, 242);
            pnlSuperior.Controls.Add(txtCodigoBarras);
            pnlSuperior.Controls.Add(txtCodigoMarca);
            pnlSuperior.Controls.Add(txtMarca);
            pnlSuperior.Controls.Add(btnBuscar);
            pnlSuperior.Controls.Add(btnBorrarFila);
            pnlSuperior.Controls.Add(btnAlternarVista);
            pnlSuperior.Controls.Add(lblSeleccionado);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Height = 82;
            pnlSuperior.Padding = new Padding(12, 10, 12, 8);
            pnlSuperior.Name = "pnlSuperior";

            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Font = new Font("Segoe UI", 10F);
            txtCodigoBarras.Location = new Point(12, 10);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.PlaceholderText = "Código de barras...";
            txtCodigoBarras.Size = new Size(210, 27);
            txtCodigoBarras.TabIndex = 0;

            // 
            // txtCodigoMarca
            // 
            txtCodigoMarca.Font = new Font("Segoe UI", 10F);
            txtCodigoMarca.Location = new Point(230, 10);
            txtCodigoMarca.Name = "txtCodigoMarca";
            txtCodigoMarca.PlaceholderText = "Código de marca...";
            txtCodigoMarca.Size = new Size(190, 27);
            txtCodigoMarca.TabIndex = 1;

            // 
            // txtMarca
            // 
            txtMarca.Font = new Font("Segoe UI", 10F);
            txtMarca.Location = new Point(428, 10);
            txtMarca.Name = "txtMarca";
            txtMarca.PlaceholderText = "Marca...";
            txtMarca.Size = new Size(210, 27);
            txtMarca.TabIndex = 2;

            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(0, 122, 204);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBuscar.Location = new Point(646, 10);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(115, 27);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += BtnBuscar_Click;

            // 
            // btnBorrarFila
            // 
            btnBorrarFila.BackColor = Color.FromArgb(220, 0, 0);
            btnBorrarFila.FlatStyle = FlatStyle.Flat;
            btnBorrarFila.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBorrarFila.Location = new Point(646, 47);
            btnBorrarFila.Name = "btnBorrarFila";
            btnBorrarFila.Size = new Size(115, 27);
            btnBorrarFila.TabIndex = 5;
            btnBorrarFila.Text = "Borrar Fila";
            btnBorrarFila.UseVisualStyleBackColor = false;
            btnBorrarFila.Click += BtnBorrarFila_Click;

            // 
            // btnAlternarVista
            // 
            btnAlternarVista.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAlternarVista.Location = new Point(770, 10);
            btnAlternarVista.Name = "btnAlternarVista";
            btnAlternarVista.Size = new Size(175, 27);
            btnAlternarVista.TabIndex = 4;
            btnAlternarVista.Text = "Ver ventas del día";
            btnAlternarVista.UseVisualStyleBackColor = true;
            btnAlternarVista.Click += BtnAlternarVista_Click;

            // 
            // lblSeleccionado
            // 
            lblSeleccionado.AutoSize = true;
            lblSeleccionado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSeleccionado.ForeColor = Color.FromArgb(35, 45, 60);
            lblSeleccionado.Location = new Point(12, 47);
            lblSeleccionado.Name = "lblSeleccionado";
            lblSeleccionado.Text = "Seleccionado: Ninguno";

            // 
            // gridCarrito
            // 
            gridCarrito.AllowUserToAddRows = false;
            gridCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCarrito.ColumnHeadersHeight = 34;
            gridCarrito.Dock = DockStyle.Fill;
            gridCarrito.Name = "gridCarrito";
            gridCarrito.ReadOnly = true;
            gridCarrito.RowHeadersWidth = 62;
            gridCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCarrito.TabIndex = 1;

            // 
            // pnlInferior
            // 
            pnlInferior.BackColor = Color.FromArgb(235, 238, 242);
            pnlInferior.Controls.Add(lblResumen);
            pnlInferior.Controls.Add(btnCobrar);
            pnlInferior.Dock = DockStyle.Bottom;
            pnlInferior.Height = 86;
            pnlInferior.Padding = new Padding(14, 16, 14, 16);
            pnlInferior.Name = "pnlInferior";

            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Dock = DockStyle.Left;
            lblResumen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResumen.Name = "lblResumen";
            lblResumen.Text = "Pares: 0  |  Total: $0.00  |  Ganancia: $0.00";

            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.FromArgb(24, 128, 56);
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Dock = DockStyle.Right;
            btnCobrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(200, 52);
            btnCobrar.Text = "Registrar venta";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += BtnCobrar_Click;

            // 
            // FrmVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1050, 680);
            Controls.Add(gridCarrito);
            Controls.Add(pnlInferior);
            Controls.Add(pnlSuperior);
            Name = "FrmVentas";
            Text = "Ventas";
            Load += FrmVentas_Load;

            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridCarrito).EndInit();
            pnlInferior.ResumeLayout(false);
            pnlInferior.PerformLayout();
            ResumeLayout(false);
        }
    }
}