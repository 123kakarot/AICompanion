using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace AICompanion.App.Services.TaskExecutor.Executors;

/// <summary>
/// Executes code generation tasks by delegating to CodeExecutionCoordinator.
/// Uses the full 6-stage pipeline: analyze → generate → test → validate → git → PR.
/// </summary>
public class CodeTaskExecutor : ITaskExecutor
{
    private readonly CodeExecutionCoordinator _coordinator;
    private readonly IProjectService _projectService;
    private readonly ILogger<CodeTaskExecutor> _logger;

    public TaskType SupportedType => TaskType.Code;

    public CodeTaskExecutor(
        CodeExecutionCoordinator coordinator,
        IProjectService projectService,
        ILogger<CodeTaskExecutor> logger)
    {
        _coordinator = coordinator;
        _projectService = projectService;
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
            reporter.ReportProgress(0, "💻 Preparing code generation...", 5);

            // Determine project path
            string? projectPath = null;

            if (interpretation.DetectedProjectId.HasValue)
            {
                var project = await _projectService.GetProjectByIdAsync(interpretation.DetectedProjectId.Value);
                projectPath = project?.LocalCodePath;
            }

            if (string.IsNullOrEmpty(projectPath))
            {
                return new TaskExecutionResult
                {
                    Success = false,
                    ErrorMessage = "No project path detected. Code generation requires a project context.",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }

            reporter.ReportProgress(0, "🔍 Analyzing requirements...", 15);

            // Create minimal task entity for CodeExecutionCoordinator
            var task = new TaskItem
            {
                Title = interpretation.Summary,
                Description = interpretation.Summary,
                Status = TaskItemStatus.InProgress
            };

            // Create minimal worker entity
            var worker = new AiWorker
            {
                WorkerId = "EXECUTOR",
                ModelName = "Gemini 2.0 Flash",
                Name = "Code Executor"
            };

            reporter.ReportProgress(0, "⚙️ Executing 6-stage code generation pipeline...", 25);
            reporter.ReportProgress(0, "Stage 1/6: Analyzing...", 30);
            reporter.ReportProgress(0, "Stage 2/6: Generating code...", 40);
            reporter.ReportProgress(0, "Stage 3/6: Generating tests...", 55);
            reporter.ReportProgress(0, "Stage 4/6: Validating...", 70);
            reporter.ReportProgress(0, "Stage 5/6: Git operations...", 85);
            reporter.ReportProgress(0, "Stage 6/6: Creating PR...", 95);

            // Execute full pipeline
            var result = await _coordinator.ExecuteTaskAsync(task, worker, projectPath);

            stopwatch.Stop();

            if (result.Success)
            {
                reporter.ReportCompletion(
                    0,
                    $"✅ Code generated: {result.GeneratedFileCount} files, {result.TestsPassed}/{result.TestsPassed + result.TestsFailed} tests passed",
                    result.PullRequestUrl);

                _logger.LogInformation("Successfully executed code generation: {PR}", result.PullRequestUrl);

                return new TaskExecutionResult
                {
                    Success = true,
                    OutputPath = result.PullRequestUrl,
                    Summary = $"Generated {result.GeneratedFileCount} files with {result.CodeCoverage}% coverage. PR: {result.PullRequestUrl}",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }
            else
            {
                return new TaskExecutionResult
                {
                    Success = false,
                    ErrorMessage = "Code generation pipeline failed. Check logs for details.",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing code generation task");
            return new TaskExecutionResult
            {
                Success = false,
                ErrorMessage = $"Code generation failed: {ex.Message}",
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }
}
