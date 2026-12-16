using Modulos.Storage;
using Modulos.Catalogo;
using Modulos.Inventario;
using Modulos.Reportes;
using Modulos.SuscripcionSync;
using Modulos.Ventas;
using Datos.Sqlite;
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
            //Aqui crear servicios que se necesiten para pasarlos a los formularios
            SQLitePCL.Batteries.Init();
            LocalCacheService localCacheService = new();

            ConexionSqlite conexionSqlite = new();
            conexionSqlite.CrearConexionAbierta();
            conexionSqlite.InicializarTablas();

            RepositorioMovimientoStockSqlite repositorioMovimientoStockSqlite = new(conexionSqlite);
            RepositorioZapatoSqlite repositorioZapatoSqlite = new(conexionSqlite);
            RepositorioVentaSqlite repositorioVentaSqlite = new(conexionSqlite);

            ServicioCatalogo servicioCatalogo = new(repositorioZapatoSqlite);
            ServicioInventario servicioInventario = new(repositorioMovimientoStockSqlite, repositorioZapatoSqlite);
            ServicioExportacionExcel servicioExportacionExcel = new();
            ServicioVentas servicioVentas = new(repositorioVentaSqlite);


            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Aqui crear otros formularios que se necesiten y pasarlos al FrmPrincipal para que los muestre en el panel central
            BarraEstadoInferior barraEstadoInferior = new(localCacheService);
            FrmVentas frmVentas = new(servicioVentas, servicioCatalogo);
            FrmInventario frmInventario = new(servicioInventario, servicioCatalogo);
            FrmMovimientosStock frmMovimientosStock = new(servicioInventario, servicioCatalogo);
            FrmReportesExcel frmReportesExcel = new();
            FrmLicenciaMultiTienda frmLicenciaMultiTienda = new(localCacheService, barraEstadoInferior);
            FrmPrincipal frmPrincipal = new(frmVentas, frmInventario, 
                frmMovimientosStock, frmReportesExcel, 
                frmLicenciaMultiTienda, barraEstadoInferior, localCacheService);
            Application.Run(frmPrincipal);
        }
    }
}