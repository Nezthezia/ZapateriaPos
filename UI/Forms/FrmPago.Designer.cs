using System.Drawing;
using System.Windows.Forms;

namespace UI.Forms
{
    partial class FrmPago
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTotal;
        private RadioButton rdoEfectivo;
        private RadioButton rdoTarjeta;
        private Label lblMonto;
        private TextBox txtMonto;
        private Label lblCambio;
        private Button btnConfirmar;
        private Button btnCancelar;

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
            lblTotal = new Label();
            rdoEfectivo = new RadioButton();
            rdoTarjeta = new RadioButton();
            lblMonto = new Label();
            txtMonto = new TextBox();
            lblCambio = new Label();
            btnConfirmar = new Button();
            btnCancelar = new Button();

            SuspendLayout();

            // lblTotal
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 18);
            lblTotal.Text = "Total a pagar: $0.00";

            // rdoEfectivo
            rdoEfectivo.AutoSize = true;
            rdoEfectivo.Font = new Font("Segoe UI", 10F);
            rdoEfectivo.Location = new Point(20, 60);
            rdoEfectivo.Text = "Efectivo";
            rdoEfectivo.CheckedChanged += MetodoPago_CheckedChanged;

            // rdoTarjeta
            rdoTarjeta.AutoSize = true;
            rdoTarjeta.Font = new Font("Segoe UI", 10F);
            rdoTarjeta.Location = new Point(140, 60);
            rdoTarjeta.Text = "Tarjeta";
            rdoTarjeta.CheckedChanged += MetodoPago_CheckedChanged;

            // lblMonto
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 10F);
            lblMonto.Location = new Point(20, 102);
            lblMonto.Text = "Monto recibido:";

            // txtMonto
            txtMonto.Font = new Font("Segoe UI", 11F);
            txtMonto.Location = new Point(200, 98);
            txtMonto.Size = new Size(190, 28);
            txtMonto.TextChanged += TxtMonto_TextChanged;

            // lblCambio
            lblCambio.AutoSize = true;
            lblCambio.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCambio.ForeColor = Color.FromArgb(24, 128, 56);
            lblCambio.Location = new Point(20, 145);
            lblCambio.Text = "Cambio: $0.00";

            // btnConfirmar
            btnConfirmar.BackColor = Color.FromArgb(24, 128, 56);
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConfirmar.Location = new Point(100, 195);
            btnConfirmar.Size = new Size(115, 36);
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Click += BtnConfirmar_Click;

            // btnCancelar
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.Location = new Point(235, 195);
            btnCancelar.Size = new Size(115, 36);
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += BtnCancelar_Click;

            // FrmPago
            AcceptButton = btnConfirmar;
            CancelButton = btnCancelar;
            ClientSize = new Size(450, 250);
            Controls.Add(lblTotal);
            Controls.Add(rdoEfectivo);
            Controls.Add(rdoTarjeta);
            Controls.Add(lblMonto);
            Controls.Add(txtMonto);
            Controls.Add(lblCambio);
            Controls.Add(btnConfirmar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cobro";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}