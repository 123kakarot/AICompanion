using System.Globalization;
using System.IO;
using System.Reflection;
using AICompanion.App.Services.Interfaces;
using ClosedXML.Excel;
using CsvHelper;
using Microsoft.Extensions.Logging;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AICompanion.App.Services;

public class ExportService : IExportService
{
    private readonly ILogger<ExportService> _logger;

    public ExportService(ILogger<ExportService> logger)
    {
        _logger = logger;

        // Configure QuestPDF license (Community edition for non-commercial use)
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<bool> ExportToCsvAsync<T>(IEnumerable<T> data, string filePath)
    {
        try
        {
            _logger.LogInformation("Exporting data to CSV: {FilePath}", filePath);

            await using var writer = new StreamWriter(filePath);
            await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            await csv.WriteRecordsAsync(data);

            _logger.LogInformation("CSV export successful: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export CSV: {FilePath}", filePath);
            return false;
        }
    }

    public async Task<bool> ExportToExcelAsync<T>(IEnumerable<T> data, string filePath, string sheetName = "Sheet1")
    {
        try
        {
            _logger.LogInformation("Exporting data to Excel: {FilePath}", filePath);

            await Task.Run(() =>
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add(sheetName);

                // Get properties for header (exclude indexed properties like indexers)
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetIndexParameters().Length == 0)  // Skip indexed properties
                    .ToArray();

                // Write headers
                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = properties[i].Name;
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    worksheet.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                // Write data
                var dataList = data.ToList();
                for (int row = 0; row < dataList.Count; row++)
                {
                    for (int col = 0; col < properties.Length; col++)
                    {
                        try
                        {
                            var value = properties[col].GetValue(dataList[row]);
                            worksheet.Cell(row + 2, col + 1).Value = value?.ToString() ?? string.Empty;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Failed to get property value: {PropertyName}", properties[col].Name);
                            worksheet.Cell(row + 2, col + 1).Value = "[Error]";
                        }
                    }
                }

                // Auto-fit columns
                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            });

            _logger.LogInformation("Excel export successful: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export Excel: {FilePath}", filePath);
            return false;
        }
    }

    public async Task<bool> ExportToPdfAsync<T>(IEnumerable<T> data, string filePath, string title = "Report")
    {
        try
        {
            _logger.LogInformation("Exporting data to PDF: {FilePath}", filePath);

            await Task.Run(() =>
            {
                // Get properties (exclude indexed properties like indexers)
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetIndexParameters().Length == 0)  // Skip indexed properties
                    .ToArray();
                var dataList = data.ToList();

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header()
                            .Text(title)
                            .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Table(table =>
                            {
                                // Define columns
                                table.ColumnsDefinition(columns =>
                                {
                                    foreach (var _ in properties)
                                    {
                                        columns.RelativeColumn();
                                    }
                                });

                                // Header row
                                table.Header(header =>
                                {
                                    foreach (var property in properties)
                                    {
                                        header.Cell().Element(CellStyle).Text(property.Name).SemiBold();
                                    }

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                    }
                                });

                                // Data rows
                                foreach (var item in dataList)
                                {
                                    foreach (var property in properties)
                                    {
                                        try
                                        {
                                            var value = property.GetValue(item);
                                            table.Cell().Element(CellStyle).Text(value?.ToString() ?? string.Empty);
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogWarning(ex, "Failed to get property value: {PropertyName}", property.Name);
                                            table.Cell().Element(CellStyle).Text("[Error]");
                                        }
                                    }

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                    }
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                                x.Span(" of ");
                                x.TotalPages();
                            });
                    });
                }).GeneratePdf(filePath);
            });

            _logger.LogInformation("PDF export successful: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export PDF: {FilePath}", filePath);
            return false;
        }
    }
}
