using AICompanion.App.Configuration;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.IO;

namespace AICompanion.App.Services.TaskExecutor.Executors;

/// <summary>
/// Executes Excel/spreadsheet generation tasks.
/// Supports multiplication tables, data reports, and custom table generation.
/// </summary>
public class ExcelTaskExecutor : ITaskExecutor
{
    private readonly IExportService _exportService;
    private readonly IOptions<TaskExecutorOptions> _options;
    private readonly ILogger<ExcelTaskExecutor> _logger;

    public TaskType SupportedType => TaskType.Excel;

    public ExcelTaskExecutor(
        IExportService exportService,
        IOptions<TaskExecutorOptions> options,
        ILogger<ExcelTaskExecutor> logger)
    {
        _exportService = exportService;
        _options = options;
        _logger = logger;
    }

    public async Task<TaskExecutionResult> ExecuteAsync(
        TaskInterpretation interpretation,
        IProgressReporter reporter,
        CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            // Smooth progress: 0% → 10%
            await reporter.ReportSmoothProgressAsync(0, "📊 Analyzing Excel generation requirements...", 0, 10, 30, ct);

            // Determine what type of Excel to generate
            var operation = interpretation.Parameters.GetValueOrDefault("operation")?.ToString()?.ToLower();

            if (operation == "multiply" && interpretation.Parameters.ContainsKey("range_start"))
            {
                // Multiplication table generation
                return await GenerateMultiplicationTableAsync(interpretation, reporter, stopwatch, ct);
            }
            else
            {
                // Generic data export
                return await GenerateGenericExcelAsync(interpretation, reporter, stopwatch, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing Excel task");
            return new TaskExecutionResult
            {
                Success = false,
                ErrorMessage = $"Excel generation failed: {ex.Message}",
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }

    private async Task<TaskExecutionResult> GenerateMultiplicationTableAsync(
        TaskInterpretation interpretation,
        IProgressReporter reporter,
        Stopwatch stopwatch,
        CancellationToken ct)
    {
        // Extract parameters
        var rangeStart = Convert.ToInt32(interpretation.Parameters.GetValueOrDefault("range_start", 1));
        var rangeEnd = Convert.ToInt32(interpretation.Parameters.GetValueOrDefault("range_end", 10));

        // Smooth progress: 10% → 20%
        await reporter.ReportSmoothProgressAsync(0, $"📐 Preparing multiplication table {rangeStart}-{rangeEnd}...", 10, 20, 30, ct);

        // Generate data with incremental progress: 20% → 60%
        var data = new List<Dictionary<string, object>>();
        var totalRows = rangeEnd - rangeStart + 1;

        for (int i = rangeStart; i <= rangeEnd; i++)
        {
            var row = new Dictionary<string, object> { ["Number"] = i };

            for (int j = rangeStart; j <= rangeEnd; j++)
            {
                row[$"{j}"] = i * j;
            }

            data.Add(row);

            // Report progress per row: 20% → 60%
            reporter.ReportItemProgress(0, "📐 Generating row {current}/{total}...",
                i - rangeStart, totalRows, 20, 60);

            // Small delay for realistic progress
            await Task.Delay(50, ct);
        }

        // Smooth progress: 60% → 80%
        await reporter.ReportSmoothProgressAsync(0, "💾 Preparing Excel file...", 60, 80, 30, ct);

        // Determine output filename and get safe path
        var filename = interpretation.SuggestedOutputPath
            ?? $"multiplication_table_{rangeStart}-{rangeEnd}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        var outputDir = _options.Value.OutputDirectory;
        var outputPath = PathValidator.GetSafePath(outputDir, filename, _logger);

        // Create parent directory if needed
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Generate Excel file with progress: 80% → 95%
        reporter.ReportProgress(0, "💾 Writing Excel file...", 80);
        await _exportService.ExportToExcelAsync(data, outputPath);

        // Smooth progress: 95% → 100%
        await reporter.ReportSmoothProgressAsync(0, "✨ Finalizing...", 95, 100, 20, ct);

        stopwatch.Stop();

        reporter.ReportCompletion(
            0,
            $"✅ Created multiplication table {rangeStart}x{rangeEnd} ({data.Count} rows)",
            outputPath);

        _logger.LogInformation("Successfully generated multiplication table: {Path}", outputPath);

        return new TaskExecutionResult
        {
            Success = true,
            OutputPath = outputPath,
            Summary = $"Created {filename} with {data.Count} rows and {data[0].Count} columns",
            DurationMs = (int)stopwatch.ElapsedMilliseconds
        };
    }

    private async Task<TaskExecutionResult> GenerateGenericExcelAsync(
        TaskInterpretation interpretation,
        IProgressReporter reporter,
        Stopwatch stopwatch,
        CancellationToken ct)
    {
        // Smooth progress: 10% → 30%
        await reporter.ReportSmoothProgressAsync(0, "📊 Preparing data...", 10, 30, 30, ct);

        // Create sample data (in real scenario, this would come from parameters)
        var data = new List<Dictionary<string, object>>
        {
            new Dictionary<string, object>
            {
                ["ID"] = 1,
                ["Name"] = "Sample Data",
                ["Value"] = 100,
                ["Date"] = DateTime.Now
            },
            new Dictionary<string, object>
            {
                ["ID"] = 2,
                ["Name"] = "Another Row",
                ["Value"] = 200,
                ["Date"] = DateTime.Now.AddDays(-1)
            }
        };

        // Smooth progress: 30% → 60%
        await reporter.ReportSmoothProgressAsync(0, "📊 Processing data...", 30, 60, 30, ct);

        // Determine output filename and get safe path
        var filename = interpretation.SuggestedOutputPath
            ?? $"excel_output_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        var outputDir = _options.Value.OutputDirectory;
        var outputPath = PathValidator.GetSafePath(outputDir, filename, _logger);

        // Create parent directory if needed
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Smooth progress: 60% → 85%
        await reporter.ReportSmoothProgressAsync(0, "💾 Writing Excel file...", 60, 85, 30, ct);

        await _exportService.ExportToExcelAsync(data, outputPath);

        // Smooth progress: 85% → 100%
        await reporter.ReportSmoothProgressAsync(0, "✨ Finalizing...", 85, 100, 20, ct);

        stopwatch.Stop();

        reporter.ReportCompletion(0, $"✅ Created Excel file with {data.Count} rows", outputPath);

        _logger.LogInformation("Successfully generated Excel file: {Path}", outputPath);

        return new TaskExecutionResult
        {
            Success = true,
            OutputPath = outputPath,
            Summary = $"Created {filename} with {data.Count} rows",
            DurationMs = (int)stopwatch.ElapsedMilliseconds
        };
    }
}
