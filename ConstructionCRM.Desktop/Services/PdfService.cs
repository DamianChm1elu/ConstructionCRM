using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ConstructionCRM.Models;
using System.Linq;

namespace ConstructionCRM.Desktop.Services
{
    public class PdfService
    {
        public PdfService()
        {
            // QuestPDF Community License configuration
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public void GenerateOrderPdf(Order order, string filePath)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text($"Protokół Zamówienia: {order.OrderNumber}")
                        .SemiBold().FontSize(24).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(20);

                            // Customer Details
                            x.Item().Text($"Klient: {order.Customer?.FullName ?? order.CustomerName}");
                            x.Item().Text($"Adres: {order.Customer?.Address ?? "Brak danych"}");
                            x.Item().Text($"Miejscowość: {order.Customer?.PostalCode} {order.Customer?.City}");
                            x.Item().Text($"Telefon: {order.Customer?.Phone ?? "-"}");
                            x.Item().Text($"Data utworzenia: {order.OrderDate:dd.MM.yyyy}");

                            // Windows Table
                            x.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.ConstantColumn(50);
                                    // columns.ConstantColumn(80); // Price removed as not in OrderWindow
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Nazwa");
                                    header.Cell().Element(CellStyle).Text("Wymiary");
                                    header.Cell().Element(CellStyle).Text("Ilość");
                                    // header.Cell().Element(CellStyle).Text("Cena (szt)");

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                    }
                                });

                                foreach (var window in order.Windows ?? Enumerable.Empty<OrderWindow>())
                                {
                                    table.Cell().Element(CellStyle).Text(window.Name);
                                    table.Cell().Element(CellStyle).Text($"{window.Width} x {window.Height} mm");
                                    table.Cell().Element(CellStyle).Text(window.Quantity.ToString());
                                    // table.Cell().Element(CellStyle).Text("-"); // Price placeholder
                                    
                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                    }
                                }
                            });
                            
                            // Summary
                            x.Item().PaddingTop(10).AlignRight().Text($"Suma całkowita: {order.TotalAmount:C}").Bold();
                            x.Item().AlignRight().Text($"Zaliczka: {order.AdvancePayment:C}");
                            x.Item().AlignRight().Text($"Pozostało do zapłaty: {(order.TotalAmount - order.AdvancePayment):C}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Dokument wygenerowany automatycznie przez ConstructionCRM");
                            x.Span($" | Strona {x.CurrentPageNumber}");
                        });
                });
            })
            .GeneratePdf(filePath);
        }
    }
}
