using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TecnoFix.Interfaces;
using TecnoFix.ViewModels;

namespace TecnoFix.Services;

public class ReportService : IReportService
{
    public byte[] GenerarExcelOrdenes(List<ReporteOrdenDto> ordenes)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Ordenes");

        var encabezados = new[]
        {
            "Orden", "Cliente", "Tipo", "Marca", "Modelo",
            "Estado", "Fecha ingreso", "Total (Bs)"
        };

        for (var columna = 0; columna < encabezados.Length; columna++)
        {
            hoja.Cell(1, columna + 1).Value = encabezados[columna];
        }

        var rangoEncabezado = hoja.Range(1, 1, 1, encabezados.Length);
        rangoEncabezado.Style.Font.Bold = true;
        rangoEncabezado.Style.Font.FontColor = XLColor.White;
        rangoEncabezado.Style.Fill.BackgroundColor = XLColor.FromHtml("#2572A9");
        rangoEncabezado.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        for (var i = 0; i < ordenes.Count; i++)
        {
            var orden = ordenes[i];
            var fila = i + 2;

            hoja.Cell(fila, 1).Value = orden.Id;
            hoja.Cell(fila, 2).Value = orden.Cliente;
            hoja.Cell(fila, 3).Value = orden.Equipo;
            hoja.Cell(fila, 4).Value = orden.Marca;
            hoja.Cell(fila, 5).Value = orden.Modelo;
            hoja.Cell(fila, 6).Value = orden.Estado;
            hoja.Cell(fila, 7).Value = orden.FechaIngreso;
            hoja.Cell(fila, 8).Value = (double)orden.Total;
            hoja.Cell(fila, 7).Style.DateFormat.Format = "dd/MM/yyyy";
            hoja.Cell(fila, 8).Style.NumberFormat.Format = "0.00";
        }

        hoja.RangeUsed()!.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        hoja.RangeUsed()!.Style.Border.InsideBorder = XLBorderStyleValues.Hair;
        hoja.Columns().AdjustToContents();

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return memoria.ToArray();
    }

    public byte[] GenerarPdfOrdenes(List<ReporteOrdenDto> ordenes)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var total = ordenes.Sum(o => o.Total);

        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header()
                    .Row(row =>
                    {
                        row.RelativeItem()
                            .Column(column =>
                            {
                                column.Item()
                                    .Text("TecnoFix")
                                    .FontSize(20)
                                    .SemiBold()
                                    .FontColor("#2572A9");
                                column.Item()
                                    .Text("Reporte integral de ordenes de servicio")
                                    .FontSize(11);
                            });

                        row.ConstantItem(150)
                            .AlignRight()
                            .Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}");
                    });

                page.Content()
                    .Column(column =>
                    {
                        column.Item().PaddingBottom(10).Text(
                            $"Ordenes: {ordenes.Count}  |  Total estimado: Bs. {total:N2}");

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(35);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                                columns.ConstantColumn(80);
                                columns.ConstantColumn(70);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("ID").SemiBold();
                                header.Cell().Text("Cliente").SemiBold();
                                header.Cell().Text("Equipo").SemiBold();
                                header.Cell().Text("Marca / Modelo").SemiBold();
                                header.Cell().Text("Estado").SemiBold();
                                header.Cell().Text("Ingreso").SemiBold();
                                header.Cell().Text("Total").SemiBold();
                            });

                            foreach (var orden in ordenes)
                            {
                                table.Cell().Text(orden.Id.ToString());
                                table.Cell().Text(orden.Cliente);
                                table.Cell().Text(orden.Equipo);
                                table.Cell().Text($"{orden.Marca} {orden.Modelo}");
                                table.Cell().Text(orden.Estado);
                                table.Cell().Text(orden.FechaIngreso.ToString("dd/MM/yyyy"));
                                table.Cell().AlignRight().Text($"Bs. {orden.Total:N2}");
                            }
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("TecnoFix - Tech Solutions | Pagina ");
                        text.CurrentPageNumber();
                        text.Span(" de ");
                        text.TotalPages();
                    });
            });
        });

        return documento.GeneratePdf();
    }
}
