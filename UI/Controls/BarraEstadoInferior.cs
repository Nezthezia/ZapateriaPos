using System;
using System.Windows.Forms;
using Modulos.Storage;

namespace UI
{
    public partial class BarraEstadoInferior : UserControl
    {
        private string _guidActual = string.Empty;

        public BarraEstadoInferior(LocalCacheService localCacheService)
        {
            InitializeComponent();
            _guidActual = localCacheService.GetId();
        }

        public void ActualizarEstado(string guid, string planTexto, string estadoSyncTexto)
        {
            _guidActual = guid;
            lblGuid.Text = $"GUID: {guid}";
            lblPlan.Text = planTexto;
            lblSyncEstado.Text = estadoSyncTexto;
        }

        private void BtnCopiarGuid_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_guidActual))
            {
                Clipboard.SetText(_guidActual);
                MessageBox.Show("GUID copiado al portapapeles.", "Licencia / Cuenta",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}