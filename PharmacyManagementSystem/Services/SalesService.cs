using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PharmacyManagementSystem.DTOs;
using PharmacyManagementSystem.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PharmacyManagementSystem.Services
{
    public class SalesService : ISalesService
    {
        private readonly ISalesRepository _salesRepository;

        public SalesService(ISalesRepository salesRepository)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            _salesRepository = salesRepository;
        }

        public async Task<List<SaleDto>> GetFilteredReport(DateTime from, DateTime to)
        {
            var records = await _salesRepository.GetByDateRange(from, to);
            return records.Select(r => new SaleDto
            {
                OrderId = r.OrderId,
                DoctorName = r.DoctorName,
                OrderDate = r.OrderDate,
                TotalAmount = r.TotalAmount,
                Status = r.Status,
                ItemCount = r.ItemCount
            }).ToList();
        }

        public async Task<List<SaleDto>> GetSalesReport()
        {
            var records = await _salesRepository.GetSales();
            return records.Select(r => new SaleDto
            {
                OrderId = r.OrderId,
                DoctorName = r.DoctorName,
                OrderDate = r.OrderDate,
                TotalAmount = r.TotalAmount,
                Status = r.Status,
                ItemCount = r.ItemCount
            }).ToList();
        }

        public async Task<byte[]> GeneratePdfReport()
        {
            var sales = await GetSalesReport();
            return CreatePdf(sales, "All Time Sales Report");
        }

        public async Task<byte[]> GenerateFilteredPdfReport(DateTime from, DateTime to)
        {
            var sales = await GetFilteredReport(from, to);
            return CreatePdf(sales, $"Sales Report: {from:yyyy-MM-dd} to {to:yyyy-MM-dd}");
        }

        private byte[] CreatePdf(List<SaleDto> sales, string title)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Element(x => ComposeHeader(x, title));
                    page.Content().Element(x => ComposeContent(x, sales));
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            });

            return document.GeneratePdf();
        }

        private void ComposeHeader(IContainer container, string title)
        {
            var titleStyle = TextStyle.Default.FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);

            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text(title).Style(titleStyle);
                    column.Item().Text($"Generated: {DateTime.Now:g}");
                });
            });
        }

        private void ComposeContent(IContainer container, List<SaleDto> sales)
        {
            container.PaddingVertical(1, Unit.Centimetre).Column(column =>
            {
                column.Spacing(5);
                
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(60);
                        columns.RelativeColumn();
                        columns.ConstantColumn(80);
                        columns.ConstantColumn(80);
                        columns.ConstantColumn(80);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Text("Order #").SemiBold();
                        header.Cell().Text("Doctor").SemiBold();
                        header.Cell().Text("Date").SemiBold();
                        header.Cell().AlignRight().Text("Items").SemiBold();
                        header.Cell().AlignRight().Text("Total").SemiBold();

                        header.Cell().ColumnSpan(5)
                            .PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                    });

                    foreach (var item in sales)
                    {
                        table.Cell().Text(item.OrderId.ToString());
                        table.Cell().Text(item.DoctorName);
                        table.Cell().Text(item.OrderDate.ToString("yyyy-MM-dd"));
                        table.Cell().AlignRight().Text(item.ItemCount.ToString());
                        table.Cell().AlignRight().Text($"${item.TotalAmount:F2}");
                    }
                });

                column.Item().PaddingTop(25).AlignRight().Text($"Total Revenue: ${sales.Sum(x => x.TotalAmount):F2}").FontSize(14).SemiBold();
            });
        }
    }
}
