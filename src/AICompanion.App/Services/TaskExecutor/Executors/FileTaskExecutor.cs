using AICompanion.App.Configuration;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace AICompanion.App.Services.TaskExecutor.Executors;

/// <summary>
/// Executes file creation/editing tasks.
/// Supports JSON, text, config files, README, etc.
/// </summary>
public class FileTaskExecutor : ITaskExecutor
{
    private readonly IGeminiService _geminiService;
    private readonly IOptions<TaskExecutorOptions> _options;
    private readonly ILogger<FileTaskExecutor> _logger;

    public TaskType SupportedType => TaskType.File;

    public FileTaskExecutor(
        IGeminiService geminiService,
        IOptions<TaskExecutorOptions> options,
        ILogger<FileTaskExecutor> logger)
    {
        _geminiService = geminiService;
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
            reporter.ReportProgress(0, "📄 Analyzing file requirements...", 10);

            // Determine filename
            var filename = interpretation.Parameters.GetValueOrDefault("filename")?.ToString()
                ?? interpretation.SuggestedOutputPath
                ?? $"output_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

            var extension = Path.GetExtension(filename).ToLowerInvariant();

            reporter.ReportProgress(0, $"✍️ Generating content for {filename}...", 40);

            // Generate file content using Gemini
            var content = await GenerateFileContentAsync(interpretation.Summary, extension);

            reporter.ReportProgress(0, "💾 Writing file to disk...", 80);

            // Ensure output directory exists and get safe path
            var outputDir = _options.Value.OutputDirectory;
            var outputPath = PathValidator.GetSafePath(outputDir, filename, _logger);

            // Create parent directory if needed
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Write file
            await File.WriteAllTextAsync(outputPath, content, ct);

            stopwatch.Stop();

            reporter.ReportCompletion(0, $"✅ Created {filename} ({content.Length} characters)", outputPath);

            _logger.LogInformation("Successfully created file: {Path}", outputPath);

            return new TaskExecutionResult
            {
                Success = true,
                OutputPath = outputPath,
                Summary = $"Created {filename} with {content.Length} characters",
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing file task");
            return new TaskExecutionResult
            {
                Success = false,
                ErrorMessage = $"File creation failed: {ex.Message}",
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }

    private async Task<string> GenerateFileContentAsync(string taskDescription, string extension)
    {
        var prompt = extension switch
        {
            ".json" => $"Generate valid JSON file based on: {taskDescription}. Return JSON only, no explanation.",
            ".md" or ".markdown" => $"Generate Markdown content for: {taskDescription}. Return markdown only.",
            ".config" or ".xml" => $"Generate XML config file for: {taskDescription}. Return XML only.",
            ".yaml" or ".yml" => $"Generate YAML file for: {taskDescription}. Return YAML only.",
            _ => $"Generate text file content for: {taskDescription}. Return content only."
        };

        var content = await _geminiService.GetSimpleResponseAsync(prompt);

        // Validate JSON if applicable
        if (extension == ".json")
        {
            try
            {
                JsonDocument.Parse(content); // Validate JSON syntax
            }
            catch (JsonException)
            {
                _logger.LogWarning("Generated JSON is invalid, wrapping in object");
                content = $"{{ \"content\": {JsonSerializer.Serialize(content)} }}";
            }
        }

        return content;
    }
}
