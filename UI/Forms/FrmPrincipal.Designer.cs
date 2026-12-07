namespace UI
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlNavegacion;
        private Button btnVentas;
        private Button btnInventario;
        private Button btnMovimientos;
        private Button btnReportes;
        private Button btnLicencia;

        private Panel pnlContenido;

        /*private Panel pnlBarraEstado;
        private Label lblGuid;
        private Button btnCopiarGuid;
        private Label lblPlan;
        private Label lblSyncEstado;*/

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
            this.pnlNavegacion = new Panel();
            this.btnVentas = new Button();
            this.btnInventario = new Button();
            this.btnMovimientos = new Button();
            this.btnReportes = new Button();
            this.btnLicencia = new Button();

            this.pnlContenido = new Panel();

            /*this.pnlBarraEstado = new Panel();
            this.lblGuid = new Label();
            this.btnCopiarGuid = new Button();
            this.lblPlan = new Label();
            this.lblSyncEstado = new Label();*/

            this.pnlNavegacion.SuspendLayout();
            //this.pnlBarraEstado.SuspendLayout();
            this.SuspendLayout();

            // pnlNavegacion (arriba)
            this.pnlNavegacion.BackColor = System.Drawing.Color.FromArgb(30, 35, 45);
            this.pnlNavegacion.Dock = DockStyle.Top;
            this.pnlNavegacion.Height = 48;
            this.pnlNavegacion.Padding = new Padding(8, 6, 8, 6);

            ConfigurarBotonNav(this.btnVentas, "Ventas", 0);
            ConfigurarBotonNav(this.btnInventario, "Inventario", 1);
            ConfigurarBotonNav(this.btnMovimientos, "Movimientos", 2);
            ConfigurarBotonNav(this.btnReportes, "Reportes Excel", 3);
            ConfigurarBotonNav(this.btnLicencia, "Licencia / Multi-tienda", 4);

            this.pnlNavegacion.Controls.Add(this.btnVentas);
            this.pnlNavegacion.Controls.Add(this.btnInventario);
            this.pnlNavegacion.Controls.Add(this.btnMovimientos);
            this.pnlNavegacion.Controls.Add(this.btnReportes);
            this.pnlNavegacion.Controls.Add(this.btnLicencia);

            // pnlContenido (centro, ocupa lo restante)
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.pnlContenido.Dock = DockStyle.Fill;

            // pnlBarraEstado (abajo)
            /*this.pnlBarraEstado.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.pnlBarraEstado.Dock = DockStyle.Bottom;
            this.pnlBarraEstado.Height = 32;
            this.pnlBarraEstado.Padding = new Padding(10, 4, 10, 4);

            this.lblGuid.AutoSize = true;
            this.lblGuid.Location = new System.Drawing.Point(10, 8);
            this.lblGuid.Text = "GUID: 00000000-0000-0000-0000-000000000000";

            this.btnCopiarGuid.Location = new System.Drawing.Point(295, 4);
            this.btnCopiarGuid.Size = new System.Drawing.Size(65, 24);
            this.btnCopiarGuid.Text = "Copiar";
            this.btnCopiarGuid.UseVisualStyleBackColor = true;
            this.btnCopiarGuid.Click += new System.EventHandler(this.BtnCopiarGuid_Click);

            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(375, 8);
            this.lblPlan.Text = "Plan: 1 Tienda (Gratis)";

            this.lblSyncEstado.AutoSize = true;
            this.lblSyncEstado.Location = new System.Drawing.Point(560, 8);
            this.lblSyncEstado.Text = "Estado: Local (SQLite)";

            this.pnlBarraEstado.Controls.Add(this.lblGuid);
            this.pnlBarraEstado.Controls.Add(this.btnCopiarGuid);
            this.pnlBarraEstado.Controls.Add(this.lblPlan);
            this.pnlBarraEstado.Controls.Add(this.lblSyncEstado);*/

            // FrmPrincipal
            // IMPORTANTE: en WinForms con Dock.Fill, agrega primero los Dock.Top/Bottom y al final Dock.Fill
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "FrmPrincipal";
            this.Text = "Sistema para Zapaterías — POS";

            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlNavegacion);
            //this.Controls.Add(this.pnlBarraEstado);

            this.Load += new System.EventHandler(this.FrmPrincipal_Load);

            this.pnlNavegacion.ResumeLayout(false);
            //this.pnlBarraEstado.ResumeLayout(false);
            //this.pnlBarraEstado.PerformLayout();
            this.ResumeLayout(false);
        }

        private void ConfigurarBotonNav(Button btn, string texto, int indice)
        {
            int ancho = indice == 4 ? 175 : 125;
            int separacion = 6;
            int posicionX = 8;

            for (int i = 0; i < indice; i++)
            {
                posicionX += (i == 4 ? 175 : 125) + separacion;
            }

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = System.Drawing.Color.White;
            btn.BackColor = System.Drawing.Color.FromArgb(45, 53, 68);
            btn.Location = new System.Drawing.Point(posicionX, 7);
            btn.Size = new System.Drawing.Size(ancho, 34);
            btn.Text = texto;
            btn.UseVisualStyleBackColor = false;
        }
    }
}