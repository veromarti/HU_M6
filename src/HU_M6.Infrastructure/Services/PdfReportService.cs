using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HU_M6.Infrastructure.Services;

public class PdfReportService : IPdfReportService
{
    public byte[] CreateSalesReportPdf(IEnumerable<Sale> sales)
    {
        var orderedSales = sales.OrderByDescending(x => x.SaleDate).ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Content().Column(column =>
                {
                    column.Item().Text("Sales report").FontSize(20).SemiBold();
                    column.Item().Text($"Generated at: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC").FontSize(9);
                    column.Item().PaddingVertical(10);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(40);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.ConstantColumn(80);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("#").SemiBold();
                            header.Cell().Element(CellStyle).Text("Date").SemiBold();
                            header.Cell().Element(CellStyle).Text("Client").SemiBold();
                            header.Cell().Element(CellStyle).AlignRight().Text("Total").SemiBold();
                        });

                        foreach (var sale in orderedSales)
                        {
                            table.Cell().Element(CellStyle).Text(sale.Id.ToString());
                            table.Cell().Element(CellStyle).Text(sale.SaleDate.ToString("yyyy-MM-dd"));
                            table.Cell().Element(CellStyle).Text(sale.Client?.FullName ?? string.Empty);
                            table.Cell().Element(CellStyle).AlignRight().Text(sale.Total.ToString("C"));
                        }
                    });

                    column.Item().PaddingTop(16).Text("Items included in each sale:");
                    foreach (var sale in orderedSales)
                    {
                        column.Item().Text($"{sale.Id} - {sale.Client?.FullName ?? "Client"} - {sale.Items.Count} item(s)");
                    }
                });
            });
        });

        using var stream = new MemoryStream();
        document.GeneratePdf(stream);
        return stream.ToArray();
    }

    private static IContainer CellStyle(IContainer container)
        => container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(4).PaddingHorizontal(2);
}
