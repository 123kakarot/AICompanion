namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for exporting data to various formats (CSV, Excel, PDF)
/// </summary>
public interface IExportService
{
    /// <summary>
    /// Export data to CSV format
    /// </summary>
    /// <typeparam name="T">Type of data to export</typeparam>
    /// <param name="data">Collection of data to export</param>
    /// <param name="filePath">Full path where the CSV file will be saved</param>
    /// <returns>True if export successful, false otherwise</returns>
    Task<bool> ExportToCsvAsync<T>(IEnumerable<T> data, string filePath);

    /// <summary>
    /// Export data to Excel format (.xlsx)
    /// </summary>
    /// <typeparam name="T">Type of data to export</typeparam>
    /// <param name="data">Collection of data to export</param>
    /// <param name="filePath">Full path where the Excel file will be saved</param>
    /// <param name="sheetName">Name of the worksheet (default: "Sheet1")</param>
    /// <returns>True if export successful, false otherwise</returns>
    Task<bool> ExportToExcelAsync<T>(IEnumerable<T> data, string filePath, string sheetName = "Sheet1");

    /// <summary>
    /// Export data to PDF format
    /// </summary>
    /// <typeparam name="T">Type of data to export</typeparam>
    /// <param name="data">Collection of data to export</param>
    /// <param name="filePath">Full path where the PDF file will be saved</param>
    /// <param name="title">Title for the PDF document</param>
    /// <returns>True if export successful, false otherwise</returns>
    Task<bool> ExportToPdfAsync<T>(IEnumerable<T> data, string filePath, string title = "Report");
}
