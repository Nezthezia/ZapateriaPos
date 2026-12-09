using System;
using System.Drawing;
using System.Windows.Forms;
using Modulos.Storage;

namespace UI
{
    public partial class FrmPrincipal : Form
    {
        private Form? _formularioActivo;
        readonly private FrmVentas frmVentas;
        readonly private FrmInventario frmInventario;
        readonly private FrmMovimientosStock frmMovimientosStock;
        readonly private FrmReportesExcel frmReportesExcel;
        readonly private FrmLicenciaMultiTienda frmLicenciaMultiTienda;
        readonly private BarraEstadoInferior barraEstadoInferior;
        readonly private LocalCacheService localCacheService;


        private string _guidActual;//modificar adelante para guardarlo

        public FrmPrincipal(FrmVentas frmVentas, FrmInventario frmInventario,
            FrmMovimientosStock frmMovimientosStock, FrmReportesExcel frmReportesExcel,
            FrmLicenciaMultiTienda frmLicenciaMultiTienda,
            BarraEstadoInferior barraEstadoInferior, LocalCacheService localCacheService)
        {
            InitializeComponent();
            EnlazarEventosNavegacion();
            this.frmVentas = frmVentas;
            this.frmInventario = frmInventario;
            this.frmMovimientosStock = frmMovimientosStock;
            this.frmReportesExcel = frmReportesExcel;
            this.frmLicenciaMultiTienda = frmLicenciaMultiTienda;
            this.barraEstadoInferior = barraEstadoInferior;
            this.barraEstadoInferior.Dock = DockStyle.Bottom;
            this.localCacheService = localCacheService;
            this.Controls.Add(this.barraEstadoInferior);
            _guidActual = localCacheService.GetId();
        }

        private void FrmPrincipal_Load(object? sender, EventArgs e)
        {
            // Al abrir, cargamos una vista inicial en el panel central
            MostrarVista(frmVentas, btnVentas);
        }

        private void EnlazarEventosNavegacion()
        {
            btnVentas.Click += (_, _) =>
                MostrarVista(frmVentas, btnVentas);

            btnInventario.Click += (_, _) =>
                MostrarVista(frmInventario, btnInventario);

            btnMovimientos.Click += (_, _) =>
                MostrarVista(frmMovimientosStock, btnMovimientos);

            btnReportes.Click += (_, _) =>
                MostrarVista(frmReportesExcel, btnReportes);

            btnLicencia.Click += (_, _) =>
                MostrarVista(frmLicenciaMultiTienda, btnLicencia);
        }

        /// <summary>
        /// Incrusta un Form dentro de pnlContenido para renderizarlo ahí sin abrir ventanas aparte.
        /// </summary>
        public void MostrarVista(Form nuevaVista, Button? botonActivo = null)
        {
            if (_formularioActivo != null)
            {
                _formularioActivo.Hide();
                _formularioActivo = null;
            }

            _formularioActivo = nuevaVista;
            nuevaVista.TopLevel = false;
            nuevaVista.FormBorderStyle = FormBorderStyle.None;
            nuevaVista.Dock = DockStyle.Fill;

            pnlContenido.Controls.Clear();
            pnlContenido.Controls.Add(nuevaVista);
            pnlContenido.Tag = nuevaVista;

            nuevaVista.Show();
            MarcarBotonActivo(botonActivo);
        }

        private void MarcarBotonActivo(Button? botonActivo)
        {
            Button[] botones = { btnVentas, btnInventario, btnMovimientos, btnReportes, btnLicencia };

            foreach (var btn in botones)
            {
                btn.BackColor = btn == botonActivo
                    ? Color.FromArgb(0, 122, 204)
                    : Color.FromArgb(45, 53, 68);
            }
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

        // Vista temporal de prueba para verificar que renderiza bien dentro de pnlContenido
        /*private static Form CrearVistaMarcador(string descripcion)
        {
            var form = new Form();
            var lbl = new Label
            {
                Text = descripcion,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular)
            };
            form.Controls.Add(lbl);
            return form;
        }*/
    }
}