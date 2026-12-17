using Entidades;
using Modulos.Catalogo;
using Modulos.Inventario;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace UI
{
    public partial class FrmMovimientosStock : Form
    {
        // Aquí luego inyectarás ServicioInventario
        private readonly ServicioInventario _servicioInventario;
        private readonly ServicioCatalogo _servicioCatalogo;
        List<MovimientoStock> movimientos = new();
        List<Zapato> catalogo = new();
        const int tamPaginacion = 10;
        int pagina = 0;

        enum FiltroEntrada
        {
            [Description("ID Movimiento")]
            IDMovimiento,

            [Description("Marca")]
            Marca,

            [Description("Talla")]
            Talla,

            [Description("Código de barras")]
            CódigoDeBarras,

            [Description("Código del calzado")]
            CódigoDelCalzado,
            [Description("ID del zapato")]
            IdZapato
        }

        public FrmMovimientosStock(ServicioInventario servicioInventario, ServicioCatalogo servicioCatalogo)
        {
            _servicioInventario = servicioInventario;
            _servicioCatalogo = servicioCatalogo;
            InitializeComponent();
            movimientos = _servicioInventario.ConsultarMovimientosPorPaginacion();
            catalogo = _servicioCatalogo.ObtenerZapatos();
        }

        private void FrmMovimientosStock_Load(object? sender, EventArgs e)
        {
            LimpiarCamposRegistro();
            gridMovimientos.DataSource = _servicioInventario.ConsultarMovimientosPorPaginacion();
        }

        private void BtnRegistrarMovimiento_Click(object? sender, EventArgs e)
        {
            string codigo = txtCodigoZapato.Text.Trim();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingresa el código de marca o código de barras del calzado.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoZapato.Focus();
                return;
            }

            Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(codigo);
            string tipo = cmbTipoMovimiento.SelectedItem?.ToString() ?? "Entrada";
            int cantidad = (int)nudCantidad.Value;
            string motivo = txtMotivo.Text.Trim();

            if(zapato == null)
            {
                MessageBox.Show($"El zapato con el codigo {codigo}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _servicioInventario.RegistrarMovimientoStock(
                new MovimientoStock
                {
                    ZapatoId = zapato.Id,
                    TipoMovimiento = Enum.Parse<TipoMovimiento>(tipo),
                    Cantidad = cantidad,
                    Motivo = motivo
                }
                );

            MessageBox.Show("Registro agregado", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCamposRegistro();
            gridMovimientos.DataSource = _servicioInventario.ConsultarMovimientosPorPaginacion();
        }

        private void Filtros_Changed(object? sender, EventArgs e)
        {
            string texto = txtBuscarMovimiento.Text.Trim();
            

            string tipoFiltro = cmbFiltroTipo.SelectedItem?.ToString() ?? "Todos";
            string filtroBusqueda = cmbCriterioBusqueda.SelectedItem?.ToString() ?? "ID Movimiento";

            var filtro = ToFiltroTipo(filtroBusqueda);
            var busqueda = Enum.Parse<TipoMovimiento>(tipoFiltro);

            if (string.IsNullOrEmpty(texto) || string.IsNullOrWhiteSpace(texto))
            {
                gridMovimientos.DataSource = _servicioInventario.ConsultarMovimientosPorPaginacion(pagina,
                    tamPaginacion, busqueda);
                return;
            }

            List<MovimientoStock> movimientos = new();
            List<Zapato> lista = new();
            
            switch(filtro)
            {
                case FiltroEntrada.CódigoDeBarras:
                    Zapato? zapato = _servicioCatalogo.ObtenerZapatosPorCodigoBarras(texto);
                    movimientos = _servicioInventario.ConsultarPorCodigoDeBarras(zapato, texto, 
                        pagina, tamPaginacion, busqueda);
                    break;
                case FiltroEntrada.CódigoDelCalzado:
                    lista = _servicioCatalogo.ObtenerZapatosPorCodigoMarca(texto);
                    movimientos = _servicioInventario.ConsultarPorCodigoDeZapato(lista, busqueda, pagina,
                        tamPaginacion);
                    break;
                case FiltroEntrada.IDMovimiento:
                    movimientos = _servicioInventario.ConsultarPorIDMovimiento(int.Parse(texto), busqueda, pagina
                        , tamPaginacion);
                    break;
                case FiltroEntrada.Marca:
                    lista = _servicioCatalogo.ObtenerZapatosPorMarca(texto);
                    movimientos = _servicioInventario.ConsultarMovimientosMedianteZapatosId(lista, busqueda, pagina,
                        tamPaginacion);
                    break;
                case FiltroEntrada.Talla:
                    lista = _servicioCatalogo.BuscarZapatosPorTalla(texto);
                    movimientos = _servicioInventario.ConsultarMovimientosMedianteZapatosId(lista, busqueda, pagina,
                        tamPaginacion);
                    break;
                case FiltroEntrada.IdZapato:
                    movimientos = _servicioInventario.ConsultarHistorialZapatoPorID(int.Parse(texto), busqueda, 
                        pagina, tamPaginacion);
                    break;
            }

            if(movimientos.Count < 1)
            {
                MessageBox.Show($"No hay movimientos con la numeracion {texto}", "Informacion", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                gridMovimientos.DataSource = null;
                return;
            }

            gridMovimientos.DataSource = movimientos;
        }

        private void BtnBuscarMovimiento_Click(object? sender, EventArgs e)
        {
            Filtros_Changed(sender, e);
        }

        private void LimpiarCamposRegistro()
        {
            txtCodigoZapato.Clear();
            cmbTipoMovimiento.SelectedIndex = 0;
            nudCantidad.Value = 1;
            txtMotivo.Clear();
            txtCodigoZapato.Focus();
        }

        private void SubirPaginaUnaVez()
        {
            pagina++;
            ValidarPaginaNoNegativa();
            RecargarMovimientosPagina();
            txtPagina.Text = pagina.ToString();
        }

        private void BajarPaginaUnaVez()
        {
            pagina--;
            ValidarPaginaNoNegativa();
            RecargarMovimientosPagina();
            txtPagina.Text = pagina.ToString();
        }

        private void ValidarPaginaNoNegativa()
        {
            if (pagina < 0)
            {
                pagina = 0;
                MessageBox.Show("La página no puede ser negativa.", "Paginación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RecargarMovimientosPagina()
        {
            btnPaginaAnterior.Enabled = pagina > 0;
        }

        private void BtnPaginaAnterior_Click(object? sender, EventArgs e)
        {
            BajarPaginaUnaVez();
            Filtros_Changed(sender, e);
        }

        private void BtnPaginaSiguiente_Click(object? sender, EventArgs e)
        {
            SubirPaginaUnaVez();
            Filtros_Changed(sender, e);
        }

        private static FiltroEntrada ToFiltroTipo(string texto) => texto?.Trim().ToLower() switch
        {
            "id movimiento" => FiltroEntrada.IDMovimiento,
            "marca" => FiltroEntrada.Marca,
            "talla" => FiltroEntrada.Talla,
            "código de barras" => FiltroEntrada.CódigoDeBarras,
            "código del calzado" => FiltroEntrada.CódigoDelCalzado,
            "ID del zapato" => FiltroEntrada.IdZapato,
            _ => throw new ArgumentException($"Valor no válido: '{texto}'")
        };
    }
}