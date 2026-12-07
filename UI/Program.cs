namespace UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Aqui crear otros formularios que se necesiten y pasarlos al FrmPrincipal para que los muestre en el panel central
            BarraEstadoInferior barraEstadoInferior = new();
            FrmVentas frmVentas = new();
            FrmInventario frmInventario = new();
            FrmMovimientosStock frmMovimientosStock = new();
            FrmReportesExcel frmReportesExcel = new();
            FrmLicenciaMultiTienda frmLicenciaMultiTienda = new(barraEstadoInferior);
            FrmPrincipal frmPrincipal = new(frmVentas, frmInventario, 
                frmMovimientosStock, frmReportesExcel, 
                frmLicenciaMultiTienda, barraEstadoInferior);
            Application.Run(frmPrincipal);
        }
    }
}