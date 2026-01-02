using AICompanion.App.Configuration;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace AICompanion.App.Services.TaskExecutor.Executors;

/// <summary>
/// Universal AI-powered task executor that can handle ANY task type.
/// Uses Gemini AI to understand and execute tasks dynamically.
/// Works ONLY within the project directory for safety.
/// </summary>
public class UniversalAiTaskExecutor : ITaskExecutor
{
    private readonly IGeminiService _geminiService;
    private readonly IOptions<TaskExecutorOptions> _options;
    private readonly ILogger<UniversalAiTaskExecutor> _logger;

    public TaskType SupportedType => TaskType.Unknown;

    public UniversalAiTaskExecutor(
        IGeminiService geminiService,
        IOptions<TaskExecutorOptions> options,
        ILogger<UniversalAiTaskExecutor> logger)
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
            // Phase 1: Understanding (0% → 20%)
            await reporter.ReportSmoothProgressAsync(0, "🤖 Understanding task requirements...", 0, 20, 50, ct);

            var taskDescription = interpretation.Summary;
            _logger.LogInformation("Universal AI Executor processing task: {Task}", taskDescription);

            // Phase 2: Planning (20% → 40%)
            await reporter.ReportSmoothProgressAsync(0, "📋 Creating execution plan...", 20, 40, 50, ct);

            var planPrompt = $@"Task: {taskDescription}

Project Directory: {_options.Value.OutputDirectory}

Create a step-by-step execution plan. Return JSON only:
{{
  ""steps"": [
    {{""action"": ""create_file|read_file|analyze|research"", ""target"": ""path/file.ext"", ""content"": ""what to do""}}
  ],
  ""expected_output"": ""description of final result""
}}

Rules:
- ALL file operations MUST be inside project directory: {_options.Value.OutputDirectory}
- Use relative paths only
- Be specific and actionable";

            var planResponse = await _geminiService.GetSimpleResponseAsync(planPrompt);
            var plan = ExtractJsonFromResponse(planResponse);

            _logger.LogInformation("Execution plan created: {Plan}", plan);

            // Phase 3: Execution (40% → 90%)
            reporter.ReportProgress(0, "⚡ Executing task...", 40);

            var executionPrompt = $@"Execute this task: {taskDescription}

Project Directory: {_options.Value.OutputDirectory}
Plan: {plan}

Now execute the task step by step. For file creation:
1. Determine appropriate file name and extension
2. Generate complete file content
3. Return result as JSON:
{{
  ""success"": true,
  ""file_created"": ""relative/path/filename.ext"",
  ""file_content"": ""full content here"",
  ""summary"": ""what was accomplished""
}}

IMPORTANT:
- Work ONLY inside: {_options.Value.OutputDirectory}
- Return complete, ready-to-use content
- Be specific and thorough";

            // Execute with progress updates
            await reporter.ReportSmoothProgressAsync(0, "⚡ AI is working on your task...", 40, 80, 80, ct);

            var executionResponse = await _geminiService.GetSimpleResponseAsync(executionPrompt);
            var result = ParseExecutionResult(executionResponse);

            // Phase 4: Saving Results (80% → 95%)
            reporter.ReportProgress(0, "💾 Saving results...", 80);

            string? outputPath = null;
            if (result.FileCreated && !string.IsNullOrEmpty(result.FileName) && !string.IsNullOrEmpty(result.FileContent))
            {
                outputPath = await SaveFileAsync(result.FileName, result.FileContent, reporter, ct);
            }

            // Phase 5: Completion (95% → 100%)
            await reporter.ReportSmoothProgressAsync(0, "✨ Finalizing...", 95, 100, 20, ct);

            stopwatch.Stop();

            var summary = !string.IsNullOrEmpty(result.Summary)
                ? result.Summary
                : outputPath != null
                    ? $"✅ Task completed - Created {Path.GetFileName(outputPath)}"
                    : "✅ Task completed successfully";

            reporter.ReportCompletion(0, summary, outputPath);

            _logger.LogInformation("Universal AI Executor completed: {Summary}", summary);

            return new TaskExecutionResult
            {
                Success = result.Success,
                OutputPath = outputPath,
                Summary = summary,
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Universal AI Executor");
            reporter.ReportError(0, $"Task execution failed: {ex.Message}");

            return new TaskExecutionResult
            {
                Success = false,
                ErrorMessage = $"AI execution failed: {ex.Message}",
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }

    private async Task<string> SaveFileAsync(
        string fileName,
        string content,
        IProgressReporter reporter,
        CancellationToken ct)
    {
        // Ensure we're working within project directory
        var outputDir = _options.Value.OutputDirectory;
        var safePath = PathValidator.GetSafePath(outputDir, fileName, _logger);

        // Create parent directory if needed
        var directory = Path.GetDirectoryName(safePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Save file
        await File.WriteAllTextAsync(safePath, content, ct);

        _logger.LogInformation("File created: {Path}", safePath);
        return safePath;
    }


    private (bool Success, bool FileCreated, string? FileName, string? FileContent, string? Summary) ParseExecutionResult(string response)
    {
        try
        {
            var json = ExtractJsonFromResponse(response);
            var data = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonDocument>(json);

            if (data == null)
            {
                return (true, false, null, null, "Task completed");
            }

            var root = data.RootElement;

            var success = root.TryGetProperty("success", out var successProp) && successProp.GetBoolean();
            var fileCreated = root.TryGetProperty("file_created", out var fileCreatedProp);
            var fileName = fileCreated ? fileCreatedProp.GetString() : null;
            var fileContent = root.TryGetProperty("file_content", out var contentProp) ? contentProp.GetString() : null;
            var summary = root.TryGetProperty("summary", out var summaryProp) ? summaryProp.GetString() : null;

            return (success, fileCreated, fileName, fileContent, summary);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse AI execution result, using raw response");
            // If JSON parsing fails, treat the entire response as the result
            return (true, false, null, null, response.Length > 200 ? response.Substring(0, 200) + "..." : response);
        }
    }

    private string ExtractJsonFromResponse(string response)
    {
        // Try to extract JSON from markdown code block
        var match = Regex.Match(response, @"```(?:json)?\s*(\{.+?\})\s*```", RegexOptions.Singleline);
        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        // Try to extract raw JSON
        match = Regex.Match(response, @"(\{.+?\})", RegexOptions.Singleline);
        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        return response;
    }
}
