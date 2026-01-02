using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.CodeGen.Interfaces;
using AICompanion.CodeGen.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.IO;

namespace AICompanion.App.Services;

/// <summary>
/// INTEGRATION HUB: Coordinates complete autonomous code execution workflow
/// Connects: Analysis → Generation → Testing → Validation → Git → PR
/// </summary>
public class CodeExecutionCoordinator
{
    private readonly AppDbContext _context;
    private readonly ICodeAnalyzer _analyzer;
    private readonly ICodeGenerator _generator;
    private readonly ITestGenerator _testGenerator;
    private readonly ICodeValidator _validator;
    private readonly GitManager _gitManager;
    private readonly PullRequestCreator _prCreator;
    private readonly ILogger<CodeExecutionCoordinator> _logger;

    public CodeExecutionCoordinator(
        AppDbContext context,
        ICodeAnalyzer analyzer,
        ICodeGenerator generator,
        ITestGenerator testGenerator,
        ICodeValidator validator,
        GitManager gitManager,
        PullRequestCreator prCreator,
        ILogger<CodeExecutionCoordinator> logger)
    {
        _context = context;
        _analyzer = analyzer;
        _generator = generator;
        _testGenerator = testGenerator;
        _validator = validator;
        _gitManager = gitManager;
        _prCreator = prCreator;
        _logger = logger;
    }

    /// <summary>
    /// MAIN ENTRY POINT: Executes complete autonomous development workflow
    /// </summary>
    public async Task<CodeExecutionResult> ExecuteTaskAsync(
        TaskItem task,
        AiWorker worker,
        string projectPath)
    {
        _logger.LogInformation(
            "🚀 Starting autonomous code execution: Task {TaskId} by Worker {WorkerId}",
            task.Id, worker.Id);

        // Create execution record
        var execution = new CodeExecution
        {
            TaskId = task.Id,
            WorkerId = worker.Id,
            StartedAt = DateTime.UtcNow,
            Status = "Analyzing"
        };

        _context.CodeExecutions.Add(execution);
        await _context.SaveChangesAsync();

        try
        {
            // ===== STAGE 1: ANALYZE =====
            _logger.LogInformation("📊 Stage 1: Analyzing task requirements");
            execution.Status = "Analyzing";
            await _context.SaveChangesAsync();

            var requirements = await _analyzer.AnalyzeTaskAsync(
                task.Description ?? task.Title,
                task.Id,
                worker.Id);

            _logger.LogInformation(
                "✅ Analysis complete: {Language}, {Type}, {Files} files",
                requirements.Language, requirements.CodeType, requirements.RequiredFiles.Count);

            // ===== STAGE 2: GENERATE CODE =====
            _logger.LogInformation("⚙️ Stage 2: Generating production code");
            execution.Status = "Generating";
            await _context.SaveChangesAsync();

            var workerContext = new Dictionary<string, object>
            {
                ["WorkerId"] = worker.Id,
                ["WorkerName"] = worker.Name,
                ["Team"] = worker.Team ?? "Unknown"
            };

            var generatedCode = await _generator.GenerateCodeAsync(requirements, workerContext);

            _logger.LogInformation(
                "✅ Generated {Count} files, {Lines} total lines",
                generatedCode.Files.Count,
                generatedCode.Files.Sum(f => f.LineCount));

            // Store generated files in database
            foreach (var file in generatedCode.Files)
            {
                _context.GeneratedCodeFiles.Add(new GeneratedCodeFile
                {
                    CodeExecutionId = execution.Id,
                    FilePath = file.FilePath,
                    FileType = file.FileType,
                    Content = file.Content,
                    LineCount = file.LineCount,
                    Language = file.Language,
                    GeneratedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();

            // ===== STAGE 3: GENERATE TESTS =====
            _logger.LogInformation("🧪 Stage 3: Generating automated tests");
            execution.Status = "Testing";
            await _context.SaveChangesAsync();

            var testFiles = await _testGenerator.GenerateTestsAsync(generatedCode, requirements);
            generatedCode.TestFiles = testFiles;

            // Store test files
            foreach (var testFile in testFiles)
            {
                _context.GeneratedCodeFiles.Add(new GeneratedCodeFile
                {
                    CodeExecutionId = execution.Id,
                    FilePath = testFile.FilePath,
                    FileType = testFile.FileType,
                    Content = testFile.Content,
                    LineCount = testFile.LineCount,
                    Language = testFile.Language,
                    GeneratedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Generated {Count} test files", testFiles.Count);

            // ===== STAGE 4: VALIDATE =====
            _logger.LogInformation("✔️ Stage 4: Validating code quality");
            execution.Status = "Validating";
            await _context.SaveChangesAsync();

            var validationResult = await _validator.ValidateAsync(generatedCode, projectPath);

            execution.TestsPassed = validationResult.TestsPassed;
            execution.TestsFailed = validationResult.TestsFailed;
            execution.CodeCoverage = validationResult.CodeCoverage;
            execution.QualityScore = validationResult.QualityScore;

            // Store test results
            foreach (var testFailure in validationResult.TestFailures)
            {
                _context.TestExecutionResults.Add(new TestExecutionResult
                {
                    CodeExecutionId = execution.Id,
                    TestName = testFailure.TestName,
                    TestType = "Unit",
                    Passed = false,
                    ErrorMessage = testFailure.ErrorMessage,
                    StackTrace = testFailure.StackTrace,
                    DurationMs = testFailure.DurationMs,
                    RunAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "✅ Validation: {Status}, Tests: {Passed}/{Total}, Coverage: {Coverage}%, Quality: {Quality}/100",
                validationResult.IsValid ? "PASSED" : "FAILED",
                validationResult.TestsPassed,
                validationResult.TestsPassed + validationResult.TestsFailed,
                validationResult.CodeCoverage,
                validationResult.QualityScore);

            // If validation failed, try to fix
            if (!validationResult.IsValid && validationResult.CompilationErrors.Any())
            {
                _logger.LogWarning("⚠️ Compilation failed, attempting auto-fix");
                execution.RetryAttempts++;

                var fixedCode = await _generator.FixCompilationErrorsAsync(
                    generatedCode,
                    validationResult.CompilationErrors);

                // Re-validate
                validationResult = await _validator.ValidateAsync(fixedCode, projectPath);

                if (validationResult.IsValid)
                {
                    _logger.LogInformation("✅ Auto-fix successful!");
                    generatedCode = fixedCode;
                }
            }

            // ===== STAGE 5: GIT OPERATIONS =====
            _logger.LogInformation("📦 Stage 5: Creating Git branch and commit");
            execution.Status = "CreatingBranch";
            await _context.SaveChangesAsync();

            var branchName = await _gitManager.CreateFeatureBranchAsync(
                task.Id,
                task.Title);

            execution.BranchName = branchName;

            // Write files to disk
            await WriteFilesToDiskAsync(generatedCode, projectPath);

            await _gitManager.StageAllChangesAsync();
            await _gitManager.CommitChangesAsync(generatedCode.Summary, task.Id);
            await _gitManager.PushToRemoteAsync(branchName);

            _logger.LogInformation("✅ Code pushed to branch: {BranchName}", branchName);

            // ===== STAGE 6: CREATE PULL REQUEST =====
            _logger.LogInformation("📝 Stage 6: Creating pull request");
            execution.Status = "CreatingPR";
            await _context.SaveChangesAsync();

            var prUrl = await _prCreator.CreatePullRequestAsync(
                generatedCode,
                validationResult,
                branchName,
                task.Id,
                task.Title);

            execution.PullRequestUrl = prUrl;

            _logger.LogInformation("✅ Pull request created: {URL}", prUrl);

            // ===== COMPLETE =====
            execution.Status = "Completed";
            execution.CompletedAt = DateTime.UtcNow;
            execution.DurationMs = (int)(execution.CompletedAt.Value - execution.StartedAt).TotalMilliseconds;
            execution.Summary = $"Successfully generated {generatedCode.Files.Count} files with {validationResult.TestsPassed} passing tests";

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "🎉 Execution complete in {Duration}ms: {Status}",
                execution.DurationMs,
                validationResult.IsValid ? "SUCCESS" : "PARTIAL SUCCESS");

            return new CodeExecutionResult
            {
                Success = true,
                ExecutionId = execution.Id,
                GeneratedFileCount = generatedCode.Files.Count,
                TestsPassed = validationResult.TestsPassed,
                TestsFailed = validationResult.TestsFailed,
                CodeCoverage = validationResult.CodeCoverage,
                QualityScore = validationResult.QualityScore,
                PullRequestUrl = prUrl,
                BranchName = branchName,
                DurationMs = execution.DurationMs.Value,
                Summary = execution.Summary
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Code execution failed for task {TaskId}", task.Id);

            execution.Status = "Failed";
            execution.CompletedAt = DateTime.UtcNow;
            execution.ErrorMessage = ex.Message;
            execution.DurationMs = (int)(execution.CompletedAt.Value - execution.StartedAt).TotalMilliseconds;

            await _context.SaveChangesAsync();

            return new CodeExecutionResult
            {
                Success = false,
                ExecutionId = execution.Id,
                ErrorMessage = ex.Message,
                DurationMs = execution.DurationMs.Value
            };
        }
    }

    /// <summary>
    /// Writes generated files to disk
    /// </summary>
    private async Task WriteFilesToDiskAsync(
        AICompanion.CodeGen.Models.GeneratedCode generatedCode,
        string projectPath)
    {
        _logger.LogInformation("💾 Writing {Count} files to disk", generatedCode.Files.Count);

        foreach (var file in generatedCode.Files.Concat(generatedCode.TestFiles))
        {
            var fullPath = Path.Combine(projectPath, file.FilePath);
            var directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(fullPath, file.Content);
            _logger.LogDebug("Written: {FilePath}", file.FilePath);
        }

        _logger.LogInformation("✅ All files written to disk");
    }

    /// <summary>
    /// Gets execution history for a worker
    /// </summary>
    public async Task<List<CodeExecution>> GetWorkerExecutionHistoryAsync(int workerId, int limit = 10)
    {
        return await _context.CodeExecutions
            .Include(e => e.Task)
            .Include(e => e.GeneratedFiles)
            .Where(e => e.WorkerId == workerId)
            .OrderByDescending(e => e.StartedAt)
            .Take(limit)
            .ToListAsync();
    }

    /// <summary>
    /// Gets execution statistics
    /// </summary>
    public async Task<ExecutionStatistics> GetExecutionStatisticsAsync()
    {
        var executions = await _context.CodeExecutions.ToListAsync();

        return new ExecutionStatistics
        {
            TotalExecutions = executions.Count,
            SuccessfulExecutions = executions.Count(e => e.Status == "Completed"),
            FailedExecutions = executions.Count(e => e.Status == "Failed"),
            AverageDurationMs = executions.Any(e => e.DurationMs.HasValue)
                ? (int)executions.Where(e => e.DurationMs.HasValue).Average(e => e.DurationMs!.Value)
                : 0,
            AverageQualityScore = executions.Any(e => e.QualityScore.HasValue)
                ? (int)executions.Where(e => e.QualityScore.HasValue).Average(e => e.QualityScore!.Value)
                : 0,
            TotalFilesGenerated = await _context.GeneratedCodeFiles.CountAsync(),
            TotalTestsPassed = executions.Sum(e => e.TestsPassed ?? 0),
            TotalTestsFailed = executions.Sum(e => e.TestsFailed ?? 0)
        };
    }
}

/// <summary>
/// Result of code execution
/// </summary>
public class CodeExecutionResult
{
    public bool Success { get; set; }
    public int ExecutionId { get; set; }
    public int GeneratedFileCount { get; set; }
    public int TestsPassed { get; set; }
    public int TestsFailed { get; set; }
    public decimal CodeCoverage { get; set; }
    public int QualityScore { get; set; }
    public string? PullRequestUrl { get; set; }
    public string? BranchName { get; set; }
    public int DurationMs { get; set; }
    public string? Summary { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Execution statistics
/// </summary>
public class ExecutionStatistics
{
    public int TotalExecutions { get; set; }
    public int SuccessfulExecutions { get; set; }
    public int FailedExecutions { get; set; }
    public int AverageDurationMs { get; set; }
    public int AverageQualityScore { get; set; }
    public int TotalFilesGenerated { get; set; }
    public int TotalTestsPassed { get; set; }
    public int TotalTestsFailed { get; set; }
}
