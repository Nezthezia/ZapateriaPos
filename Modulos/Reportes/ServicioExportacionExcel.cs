using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using Entidades;

namespace Modulos.Reportes
{
    public class ServicioExportacionExcel
    {
        public void ExportarVentas(List<Venta> ventas, string rutaArchivoDestino)
        {
            using var workbook = new XLWorkbook();

            GenerarHojaDetalle(workbook, ventas);
            GenerarHojaResumenTickets(workbook, ventas);

            workbook.SaveAs(rutaArchivoDestino);
        }

        private static void GenerarHojaDetalle(XLWorkbook workbook, List<Venta> ventas)
        {
            var hoja = workbook.Worksheets.Add("Detalle de Ventas");

            // 1. Encabezados
            hoja.Cell(1, 1).Value = "Fecha y Hora";
            hoja.Cell(1, 2).Value = "Folio Venta";
            hoja.Cell(1, 3).Value = "Código Ref.";
            hoja.Cell(1, 4).Value = "Talla";
            hoja.Cell(1, 5).Value = "Pares";
            hoja.Cell(1, 6).Value = "Precio Compra";
            hoja.Cell(1, 7).Value = "Precio Venta";
            hoja.Cell(1, 8).Value = "Subtotal";
            hoja.Cell(1, 9).Value = "Ganancia";

            var rangoHeader = hoja.Range("A1:I1");
            rangoHeader.Style.Font.Bold = true;
            rangoHeader.Style.Fill.BackgroundColor = XLColor.LightGray;

            // 2. Llenar filas recorriendo cada venta y sus detalles
            int fila = 2;
            foreach (var v in ventas)
            {
                if (v.Detalles == null || v.Detalles.Count == 0)
                    continue;

                string folioCorto = v.VentaGuid.ToString("N")[..8].ToUpperInvariant();

                foreach (var d in v.Detalles)
                {
                    hoja.Cell(fila, 1).Value = v.FechaHora;
                    hoja.Cell(fila, 2).Value = folioCorto;
                    hoja.Cell(fila, 3).Value = d.CodigoReferencia;
                    hoja.Cell(fila, 4).Value = d.TallaVendida;
                    hoja.Cell(fila, 5).Value = d.CantidadPares;
                    hoja.Cell(fila, 6).Value = d.PrecioCompraUnitario;
                    hoja.Cell(fila, 7).Value = d.PrecioVentaUnitario;
                    hoja.Cell(fila, 8).Value = d.Subtotal;
                    hoja.Cell(fila, 9).Value = d.Ganancia;

                    hoja.Range(fila, 6, fila, 9).Style.NumberFormat.Format = "$#,##0.00";
                    fila++;
                }
            }

            // 3. Fila de totales con fórmulas reales de Excel
            if (fila > 2)
            {
                hoja.Cell(fila, 4).Value = "TOTALES:";
                hoja.Cell(fila, 4).Style.Font.Bold = true;

                hoja.Cell(fila, 5).FormulaA1 = $"=SUM(E2:E{fila - 1})";
                hoja.Cell(fila, 8).FormulaA1 = $"=SUM(H2:H{fila - 1})";
                hoja.Cell(fila, 9).FormulaA1 = $"=SUM(I2:I{fila - 1})";

                var rangoTotales = hoja.Range(fila, 4, fila, 9);
                rangoTotales.Style.Font.Bold = true;
                hoja.Range(fila, 8, fila, 9).Style.NumberFormat.Format = "$#,##0.00";
            }

            hoja.Columns().AdjustToContents();
        }

        private static void GenerarHojaResumenTickets(XLWorkbook workbook, List<Venta> ventas)
        {
            var hoja = workbook.Worksheets.Add("Resumen por Ticket");

            hoja.Cell(1, 1).Value = "Fecha y Hora";
            hoja.Cell(1, 2).Value = "Folio Venta";
            hoja.Cell(1, 3).Value = "Venta GUID";
            hoja.Cell(1, 4).Value = "Total Pares";
            hoja.Cell(1, 5).Value = "Total Venta";
            hoja.Cell(1, 6).Value = "Ganancia Total";

            var rangoHeader = hoja.Range("A1:F1");
            rangoHeader.Style.Font.Bold = true;
            rangoHeader.Style.Fill.BackgroundColor = XLColor.LightGray;

            int fila = 2;
            foreach (var v in ventas)
            {
                hoja.Cell(fila, 1).Value = v.FechaHora;
                hoja.Cell(fila, 2).Value = v.VentaGuid.ToString("N")[..8].ToUpperInvariant();
                hoja.Cell(fila, 3).Value = v.VentaGuid.ToString();
                hoja.Cell(fila, 4).Value = v.CantidadTotalPares;
                hoja.Cell(fila, 5).Value = v.TotalVenta;
                hoja.Cell(fila, 6).Value = v.GananciaTotal;

                hoja.Range(fila, 5, fila, 6).Style.NumberFormat.Format = "$#,##0.00";
                fila++;
            }

            if (fila > 2)
            {
                hoja.Cell(fila, 3).Value = "TOTALES:";
                hoja.Cell(fila, 3).Style.Font.Bold = true;

                hoja.Cell(fila, 4).FormulaA1 = $"=SUM(D2:D{fila - 1})";
                hoja.Cell(fila, 5).FormulaA1 = $"=SUM(E2:E{fila - 1})";
                hoja.Cell(fila, 6).FormulaA1 = $"=SUM(F2:F{fila - 1})";

                var rangoTotales = hoja.Range(fila, 3, fila, 6);
                rangoTotales.Style.Font.Bold = true;
                hoja.Range(fila, 5, fila, 6).Style.NumberFormat.Format = "$#,##0.00";
            }

            hoja.Columns().AdjustToContents();
        }
    }
}