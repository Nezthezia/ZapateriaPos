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
            var hoja = workbook.Worksheets.Add("Reporte de Ventas");

            // 1. Encabezados
            hoja.Cell(1, 1).Value = "Fecha y Hora";
            hoja.Cell(1, 2).Value = "Código Ref.";
            hoja.Cell(1, 3).Value = "Talla";
            hoja.Cell(1, 4).Value = "Pares";
            hoja.Cell(1, 5).Value = "Precio Compra";
            hoja.Cell(1, 6).Value = "Precio Venta";
            hoja.Cell(1, 7).Value = "Total Venta";
            hoja.Cell(1, 8).Value = "Ganancia";

            // Estilo rápido para encabezados
            var rangoHeader = hoja.Range("A1:H1");
            rangoHeader.Style.Font.Bold = true;
            rangoHeader.Style.Fill.BackgroundColor = XLColor.LightGray;

            // 2. Llenar filas desde la lista
            int fila = 2;
            foreach (var v in ventas)
            {
                hoja.Cell(fila, 1).Value = v.FechaHora;
                hoja.Cell(fila, 2).Value = v.CodigoReferencia;
                hoja.Cell(fila, 3).Value = v.TallaVendida;
                hoja.Cell(fila, 4).Value = v.CantidadPares;
                hoja.Cell(fila, 5).Value = v.PrecioCompraUnitario;
                hoja.Cell(fila, 6).Value = v.PrecioVentaUnitario;
                hoja.Cell(fila, 7).Value = v.TotalVenta;
                hoja.Cell(fila, 8).Value = v.GananciaTotal;

                // Formato de moneda MXN
                hoja.Range(fila, 5, fila, 8).Style.NumberFormat.Format = "$#,##0.00";
                fila++;
            }

            // 3. Fila de totales al final (con fórmulas reales de Excel)
            if (ventas.Any())
            {
                hoja.Cell(fila, 3).Value = "TOTALES:";
                hoja.Cell(fila, 3).Style.Font.Bold = true;

                hoja.Cell(fila, 4).FormulaA1 = $"=SUM(D2:D{fila - 1})";
                hoja.Cell(fila, 7).FormulaA1 = $"=SUM(G2:G{fila - 1})";
                hoja.Cell(fila, 8).FormulaA1 = $"=SUM(H2:H{fila - 1})";

                var rangoTotales = hoja.Range(fila, 3, fila, 8);
                rangoTotales.Style.Font.Bold = true;
                hoja.Range(fila, 7, fila, 8).Style.NumberFormat.Format = "$#,##0.00";
            }

            // 4. Ajustar ancho de columnas automáticamente y guardar
            hoja.Columns().AdjustToContents();
            workbook.SaveAs(rutaArchivoDestino);
        }
    }
}