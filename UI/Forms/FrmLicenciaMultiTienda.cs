using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Entidades;
using Modulos.SuscripcionSync;
using Modulos.Storage;

namespace UI
{
    public partial class FrmLicenciaMultiTienda : Form
    {
        // Aquí luego inyectarás ServicioLicencia
        private readonly object? _servicioLicencia;
        readonly private BarraEstadoInferior _barraEstadoInferior;
        readonly private LocalCacheService _localCacheService;
        readonly private string _guidCuenta;

        public FrmLicenciaMultiTienda(LocalCacheService localCacheService, BarraEstadoInferior barraEstadoInferior,
            object? servicioLicencia = null)
        {
            _servicioLicencia = servicioLicencia;
            _barraEstadoInferior = barraEstadoInferior;
            _localCacheService = localCacheService;
            _guidCuenta = localCacheService.GetId();
            InitializeComponent();
            txtGuidCuenta.Text = _guidCuenta;
            //Aqui leer si alguna vez estuvo activa la suscripción y si está vencida o cancelada, para mostrar el estado visual correspondiente
            AplicarEstadoVisual(estadoPago: EstadoPago.Inactivo, fechaVencimiento: null);
        }

        private void FrmLicenciaMultiTienda_Load(object? sender, EventArgs e)
        {
            // Pendiente: leer el GUID persistido localmente y el último estado conocido desde ServicioLicencia
            txtGuidCuenta.Text = _guidCuenta;

            //Aqui leer si alguna vez estuvo activa la suscripción y si está vencida o cancelada, para mostrar el estado visual correspondiente
            AplicarEstadoVisual(estadoPago: EstadoPago.Inactivo, fechaVencimiento: null);
        }

        private void BtnCopiarGuid_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtGuidCuenta.Text))
            {
                Clipboard.SetText(txtGuidCuenta.Text);
                MessageBox.Show("GUID copiado al portapapeles.", "Licencia / Multi-tienda",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnAbrirPortalWeb_Click(object? sender, EventArgs e)
        {
            // URL de ejemplo para vincular el GUID con Google OAuth y Mercado Pago / Stripe
            string urlPortal = $"https://tusitio-zapateria.com/vincular?guid={Uri.EscapeDataString(txtGuidCuenta.Text)}";

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = urlPortal,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir el navegador:\n{ex.Message}", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnVerificarEstado_Click(object? sender, EventArgs e)
        {
            // Pendiente: consultar API/MySQL mediante ServicioLicencia para obtener Activa, Vencida o Cancelada
            MessageBox.Show("Verificación lista para conectar con ServicioLicencia.", "Licencia / Multi-tienda",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void AplicarEstadoVisual(EstadoPago estadoPago, DateTime? fechaVencimiento)
        {
            switch (estadoPago)
            {
                case EstadoPago.Activo:
                    lblTituloPlan.Text = "Plan actual: Multi-tienda (Activa)";
                    lblEstadoActual.Text = "Estado suscripción: Activo";
                    lblEstadoActual.ForeColor = Color.FromArgb(25, 135, 84);
                    lblVencimiento.Text = fechaVencimiento.HasValue
                        ? $"Vencimiento: {fechaVencimiento.Value:dd/MM/yyyy}"
                        : "Vencimiento: Vigente";
                    lblDescripcionModo.Text = "Sincronización multi-sucursal habilitada (SQLite local primero + respaldo en la nube).";
                    break;

                case EstadoPago.Vencido:
                    lblTituloPlan.Text = "Plan actual: Multi-tienda (Vencida)";
                    lblEstadoActual.Text = "Estado suscripción: Vencido";
                    lblEstadoActual.ForeColor = Color.FromArgb(180, 110, 0);
                    lblVencimiento.Text = fechaVencimiento.HasValue
                        ? $"Venció el: {fechaVencimiento.Value:dd/MM/yyyy}"
                        : "Vencimiento: Suscripción vencida";
                    lblDescripcionModo.Text = "Renueva en la web para reanudar la sincronización entre tiendas; local sigue operando.";
                    break;

                case EstadoPago.Cancelado:
                    lblTituloPlan.Text = "Plan actual: 1 Tienda (Gratis)";
                    lblEstadoActual.Text = "Estado suscripción: Cancelado";
                    lblEstadoActual.ForeColor = Color.FromArgb(45, 53, 68);
                    lblVencimiento.Text = "Vencimiento: No aplica";
                    lblDescripcionModo.Text = "Operando 100% en local con SQLite sin requerir internet ni pago mensual.";
                    break;
                case EstadoPago.Inactivo:
                    lblTituloPlan.Text = "Plan actual: 1 Tienda (Gratis)";
                    lblEstadoActual.Text = "Estado suscripción: Inactivo";
                    lblEstadoActual.ForeColor = Color.FromArgb(45, 53, 68);
                    lblVencimiento.Text = "Vencimiento: No aplica";
                    lblDescripcionModo.Text = "Operando 100% en local con SQLite sin requerir internet ni pago mensual.";
                    break;
            }
            _barraEstadoInferior.ActualizarEstado(_guidCuenta, lblTituloPlan.Text, lblEstadoActual.Text);
        }
    }
}