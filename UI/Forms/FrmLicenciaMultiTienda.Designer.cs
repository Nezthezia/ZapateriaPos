namespace UI
{
    partial class FrmLicenciaMultiTienda
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTarjetaEstado;
        private Label lblTituloPlan;
        private Label lblEstadoActual;
        private Label lblVencimiento;
        private Label lblDescripcionModo;

        private Panel pnlVinculacion;
        private Label lblInstruccionGuid;
        private TextBox txtGuidCuenta;
        private Button btnCopiarGuid;
        private Button btnAbrirPortalWeb;
        private Button btnVerificarEstado;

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
            this.pnlTarjetaEstado = new Panel();
            this.lblTituloPlan = new Label();
            this.lblEstadoActual = new Label();
            this.lblVencimiento = new Label();
            this.lblDescripcionModo = new Label();

            this.pnlVinculacion = new Panel();
            this.lblInstruccionGuid = new Label();
            this.txtGuidCuenta = new TextBox();
            this.btnCopiarGuid = new Button();
            this.btnAbrirPortalWeb = new Button();
            this.btnVerificarEstado = new Button();

            this.pnlTarjetaEstado.SuspendLayout();
            this.pnlVinculacion.SuspendLayout();
            this.SuspendLayout();

            // pnlTarjetaEstado (arriba: resumen del plan actual)
            this.pnlTarjetaEstado.BackColor = System.Drawing.Color.White;
            this.pnlTarjetaEstado.BorderStyle = BorderStyle.FixedSingle;
            this.pnlTarjetaEstado.Location = new System.Drawing.Point(20, 20);
            this.pnlTarjetaEstado.Size = new System.Drawing.Size(740, 145);

            this.lblTituloPlan.AutoSize = true;
            this.lblTituloPlan.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTituloPlan.Location = new System.Drawing.Point(16, 15);
            this.lblTituloPlan.Text = "Plan actual: 1 Tienda (Gratis)";

            this.lblEstadoActual.AutoSize = true;
            this.lblEstadoActual.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstadoActual.ForeColor = System.Drawing.Color.FromArgb(45, 53, 68);
            this.lblEstadoActual.Location = new System.Drawing.Point(16, 48);
            this.lblEstadoActual.Text = "Estado suscripción: Cancelada (Modo Local SQLite)";

            this.lblVencimiento.AutoSize = true;
            this.lblVencimiento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVencimiento.Location = new System.Drawing.Point(16, 74);
            this.lblVencimiento.Text = "Vencimiento: No aplica en modo gratuito";

            this.lblDescripcionModo.AutoSize = true;
            this.lblDescripcionModo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescripcionModo.ForeColor = System.Drawing.Color.DimGray;
            this.lblDescripcionModo.Location = new System.Drawing.Point(16, 102);
            this.lblDescripcionModo.Text = "En modo gratuito la caja opera 100% local en SQLite sin requerir internet.";

            this.pnlTarjetaEstado.Controls.Add(this.lblTituloPlan);
            this.pnlTarjetaEstado.Controls.Add(this.lblEstadoActual);
            this.pnlTarjetaEstado.Controls.Add(this.lblVencimiento);
            this.pnlTarjetaEstado.Controls.Add(this.lblDescripcionModo);

            // pnlVinculacion (abajo: GUID y acciones web)
            this.pnlVinculacion.BackColor = System.Drawing.Color.White;
            this.pnlVinculacion.BorderStyle = BorderStyle.FixedSingle;
            this.pnlVinculacion.Location = new System.Drawing.Point(20, 182);
            this.pnlVinculacion.Size = new System.Drawing.Size(740, 165);

            this.lblInstruccionGuid.AutoSize = true;
            this.lblInstruccionGuid.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInstruccionGuid.Location = new System.Drawing.Point(16, 16);
            this.lblInstruccionGuid.Text = "GUID de cuenta / instalación (para vincular varias tiendas en la web):";

            this.txtGuidCuenta.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.txtGuidCuenta.Location = new System.Drawing.Point(16, 46);
            this.txtGuidCuenta.ReadOnly = true;
            this.txtGuidCuenta.Size = new System.Drawing.Size(340, 24);

            this.btnCopiarGuid.Location = new System.Drawing.Point(366, 45);
            this.btnCopiarGuid.Size = new System.Drawing.Size(110, 27);
            this.btnCopiarGuid.Text = "Copiar GUID";
            this.btnCopiarGuid.UseVisualStyleBackColor = true;

            this.btnAbrirPortalWeb.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnAbrirPortalWeb.FlatStyle = FlatStyle.Flat;
            this.btnAbrirPortalWeb.ForeColor = System.Drawing.Color.White;
            this.btnAbrirPortalWeb.Location = new System.Drawing.Point(16, 95);
            this.btnAbrirPortalWeb.Size = new System.Drawing.Size(220, 36);
            this.btnAbrirPortalWeb.Text = "Activar Multi-tienda en la web";
            this.btnAbrirPortalWeb.UseVisualStyleBackColor = false;

            this.btnVerificarEstado.Location = new System.Drawing.Point(248, 95);
            this.btnVerificarEstado.Size = new System.Drawing.Size(190, 36);
            this.btnVerificarEstado.Text = "Verificar estado de plan";
            this.btnVerificarEstado.UseVisualStyleBackColor = true;

            this.pnlVinculacion.Controls.Add(this.lblInstruccionGuid);
            this.pnlVinculacion.Controls.Add(this.txtGuidCuenta);
            this.pnlVinculacion.Controls.Add(this.btnCopiarGuid);
            this.pnlVinculacion.Controls.Add(this.btnAbrirPortalWeb);
            this.pnlVinculacion.Controls.Add(this.btnVerificarEstado);

            // FrmLicenciaMultiTienda
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Name = "FrmLicenciaMultiTienda";
            this.Text = "Licencia y Multi-tienda";

            this.Controls.Add(this.pnlTarjetaEstado);
            this.Controls.Add(this.pnlVinculacion);

            this.Load += new System.EventHandler(this.FrmLicenciaMultiTienda_Load);
            this.btnCopiarGuid.Click += new System.EventHandler(this.BtnCopiarGuid_Click);
            this.btnAbrirPortalWeb.Click += new System.EventHandler(this.BtnAbrirPortalWeb_Click);
            this.btnVerificarEstado.Click += new System.EventHandler(this.BtnVerificarEstado_Click);

            this.pnlTarjetaEstado.ResumeLayout(false);
            this.pnlTarjetaEstado.PerformLayout();
            this.pnlVinculacion.ResumeLayout(false);
            this.pnlVinculacion.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}