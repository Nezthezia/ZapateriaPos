namespace UI
{
    partial class BarraEstadoInferior
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblGuid;
        private Button btnCopiarGuid;
        private Label lblPlan;
        private Label lblSyncEstado;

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
            this.Dock = DockStyle.Bottom;
            this.Height = 32;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);

            this.lblGuid = new Label();
            this.btnCopiarGuid = new Button();
            this.lblPlan = new Label();
            this.lblSyncEstado = new Label();

            this.SuspendLayout();

            // lblGuid
            this.lblGuid.AutoSize = true;
            this.lblGuid.Location = new System.Drawing.Point(10, 8);
            this.lblGuid.Text = "GUID: 00000000-0000-0000-0000-000000000000";

            // btnCopiarGuid
            this.btnCopiarGuid.Location = new System.Drawing.Point(295, 4);
            this.btnCopiarGuid.Size = new System.Drawing.Size(65, 24);
            this.btnCopiarGuid.Text = "Copiar";
            this.btnCopiarGuid.UseVisualStyleBackColor = true;

            // lblPlan
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(375, 8);
            this.lblPlan.Text = "Plan: 1 Tienda (Gratis)";

            // lblSyncEstado
            this.lblSyncEstado.AutoSize = true;
            this.lblSyncEstado.Location = new System.Drawing.Point(560, 8);
            this.lblSyncEstado.Text = "Estado: Local (SQLite)";

            // BarraEstadoInferior
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
            this.Controls.Add(this.lblGuid);
            this.Controls.Add(this.btnCopiarGuid);
            this.Controls.Add(this.lblPlan);
            this.Controls.Add(this.lblSyncEstado);
            this.Name = "BarraEstadoInferior";
            this.Size = new System.Drawing.Size(960, 32);

            this.btnCopiarGuid.Click += new System.EventHandler(this.BtnCopiarGuid_Click);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}