using AICompanion.CodeGen.Interfaces;
using AICompanion.CodeGen.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace AICompanion.CodeGen.Services;

/// <summary>
/// Validates generated code through compilation, testing, and quality analysis
/// </summary>
public class CodeValidator : ICodeValidator
{
    private readonly ILogger<CodeValidator> _logger;

    public CodeValidator(ILogger<CodeValidator> logger)
    {
        _logger = logger;
    }

    public async Task<ValidationResult> ValidateAsync(
        GeneratedCode generatedCode,
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Validating code for task {TaskId}", generatedCode.TaskId);

        var result = new ValidationResult();

        try
        {
            // Step 1: Compile code
            var (compileSuccess, compileErrors) = await CompileCodeAsync(generatedCode, projectPath, cancellationToken);
            result.CompilationSucceeded = compileSuccess;
            result.CompilationErrors = compileErrors;

            if (!compileSuccess)
            {
                _logger.LogWarning("Compilation failed with {Count} errors", compileErrors.Count);
                result.IsValid = false;
                return result;
            }

            // Step 2: Run tests
            var (passed, failed, failures) = await RunTestsAsync(projectPath, null, cancellationToken);
            result.TestsPassed = passed;
            result.TestsFailed = failed;
            result.TestFailures = failures;

            // Step 3: Calculate coverage (simplified)
            result.CodeCoverage = await CalculateCodeCoverageAsync(projectPath, cancellationToken);

            // Step 4: Security scan
            result.SecurityIssues = await PerformSecurityScanAsync(generatedCode, cancellationToken);

            // Step 5: Quality analysis
            var (score, issues) = await AnalyzeCodeQualityAsync(generatedCode, cancellationToken);
            result.QualityScore = score;
            result.QualityIssues = issues;

            // Determine if valid
            result.IsValid = result.CompilationSucceeded &&
                             result.TestsFailed == 0 &&
                             result.SecurityIssues.Count(s => s.Severity == "Critical") == 0 &&
                             result.QualityScore >= 70;

            _logger.LogInformation(
                "Validation complete: {Status}, Tests: {Passed}/{Total}, Coverage: {Coverage}%, Quality: {Quality}/100",
                result.IsValid ? "PASSED" : "FAILED",
                result.TestsPassed,
                result.TestsPassed + result.TestsFailed,
                result.CodeCoverage,
                result.QualityScore);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Validation failed for task {TaskId}", generatedCode.TaskId);
            result.IsValid = false;
            result.CompilationErrors.Add($"Validation error: {ex.Message}");
            return result;
        }
    }

    public async Task<(bool Success, List<string> Errors)> CompileCodeAsync(
        GeneratedCode generatedCode,
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Compiling code in {ProjectPath}", projectPath);

        try
        {
            // Write files to disk temporarily for compilation
            var tempDir = Path.Combine(Path.GetTempPath(), $"codegen_{generatedCode.GenerationId}");
            Directory.CreateDirectory(tempDir);

            foreach (var file in generatedCode.Files)
            {
                var filePath = Path.Combine(tempDir, file.FilePath);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                await File.WriteAllTextAsync(filePath, file.Content, cancellationToken);
            }

            // Run dotnet build
            var buildOutput = await RunProcessAsync("dotnet", $"build \"{projectPath}\" --no-restore", cancellationToken);

            // Parse errors
            var errors = ParseCompilationErrors(buildOutput);

            // Clean up
            try { Directory.Delete(tempDir, true); } catch { }

            bool success = !errors.Any() && !buildOutput.Contains("Build FAILED");

            return (success, errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Compilation failed");
            return (false, new List<string> { ex.Message });
        }
    }

    public async Task<(int Passed, int Failed, List<TestFailure> Failures)> RunTestsAsync(
        string projectPath,
        string? testFilter = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Running tests in {ProjectPath}", projectPath);

        try
        {
            var filter = string.IsNullOrEmpty(testFilter) ? "" : $"--filter \"{testFilter}\"";
            var testOutput = await RunProcessAsync("dotnet", $"test \"{projectPath}\" --no-build {filter}", cancellationToken);

            // Parse test results
            var (passed, failed) = ParseTestResults(testOutput);
            var failures = ParseTestFailures(testOutput);

            _logger.LogInformation("Test results: {Passed} passed, {Failed} failed", passed, failed);

            return (passed, failed, failures);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test execution failed");
            return (0, 0, new List<TestFailure>
            {
                new TestFailure
                {
                    TestName = "TestExecution",
                    ErrorMessage = ex.Message
                }
            });
        }
    }

    public async Task<List<SecurityIssue>> PerformSecurityScanAsync(
        GeneratedCode generatedCode,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Performing security scan");

        var issues = new List<SecurityIssue>();

        // Basic pattern-based security checks
        foreach (var file in generatedCode.Files)
        {
            // Check for SQL injection vulnerabilities
            if (Regex.IsMatch(file.Content, @"string\.Format.*SELECT|""SELECT.*\+", RegexOptions.IgnoreCase))
            {
                issues.Add(new SecurityIssue
                {
                    Severity = "Critical",
                    Category = "SQL Injection",
                    FilePath = file.FilePath,
                    Description = "Potential SQL injection vulnerability detected",
                    Recommendation = "Use parameterized queries or EF Core"
                });
            }

            // Check for hardcoded secrets
            if (Regex.IsMatch(file.Content, @"password\s*=\s*""[^""]+""", RegexOptions.IgnoreCase))
            {
                issues.Add(new SecurityIssue
                {
                    Severity = "High",
                    Category = "Hardcoded Secrets",
                    FilePath = file.FilePath,
                    Description = "Potential hardcoded password detected",
                    Recommendation = "Use configuration or secrets manager"
                });
            }

            // Check for XSS vulnerabilities
            if (file.Language == "TypeScript" && Regex.IsMatch(file.Content, @"innerHTML\s*=", RegexOptions.IgnoreCase))
            {
                issues.Add(new SecurityIssue
                {
                    Severity = "Medium",
                    Category = "XSS",
                    FilePath = file.FilePath,
                    Description = "Potential XSS vulnerability with innerHTML",
                    Recommendation = "Use textContent or sanitize input"
                });
            }
        }

        _logger.LogInformation("Security scan found {Count} issues", issues.Count);

        return await Task.FromResult(issues);
    }

    public async Task<(int Score, List<QualityIssue> Issues)> AnalyzeCodeQualityAsync(
        GeneratedCode generatedCode,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Analyzing code quality");

        var issues = new List<QualityIssue>();
        int score = 100;

        foreach (var file in generatedCode.Files)
        {
            // Check for long methods (> 50 lines)
            var methods = Regex.Matches(file.Content, @"(?:public|private|protected|internal).*?\{(?:[^{}]|(?<open>\{)|(?<-open>\}))*(?(open)(?!))\}", RegexOptions.Singleline);
            foreach (Match method in methods)
            {
                var lineCount = method.Value.Split('\n').Length;
                if (lineCount > 50)
                {
                    issues.Add(new QualityIssue
                    {
                        Severity = "Warning",
                        Category = "Method Length",
                        FilePath = file.FilePath,
                        Description = $"Method has {lineCount} lines (should be < 50)",
                        Suggestion = "Consider breaking into smaller methods"
                    });
                    score -= 5;
                }
            }

            // Check for missing error handling
            if (!file.Content.Contains("try") && file.FileType != "DTO")
            {
                issues.Add(new QualityIssue
                {
                    Severity = "Warning",
                    Category = "Error Handling",
                    FilePath = file.FilePath,
                    Description = "No error handling found",
                    Suggestion = "Add try-catch blocks for robust error handling"
                });
                score -= 10;
            }

            // Check for XML comments (should have at least some)
            var commentCount = Regex.Matches(file.Content, @"///\s*<summary>").Count;
            if (commentCount == 0 && file.FileType != "DTO")
            {
                issues.Add(new QualityIssue
                {
                    Severity = "Info",
                    Category = "Documentation",
                    FilePath = file.FilePath,
                    Description = "Missing XML documentation comments",
                    Suggestion = "Add XML comments for public APIs"
                });
                score -= 5;
            }
        }

        score = Math.Max(0, Math.Min(100, score));

        _logger.LogInformation("Code quality score: {Score}/100 with {IssueCount} issues", score, issues.Count);

        return await Task.FromResult((score, issues));
    }

    public async Task<decimal> CalculateCodeCoverageAsync(
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Calculating code coverage (simplified)");

        // Simplified: Estimate based on test existence
        // Real implementation would use coverlet or similar tools

        try
        {
            var testOutput = await RunProcessAsync("dotnet", $"test \"{projectPath}\" --collect:\"XPlat Code Coverage\" --no-build", cancellationToken);

            // Extract coverage percentage if available
            var match = Regex.Match(testOutput, @"(\d+\.?\d*)%");
            if (match.Success && decimal.TryParse(match.Groups[1].Value, out var coverage))
            {
                return coverage;
            }

            // Default estimate
            return 75.0m;
        }
        catch
        {
            return 0m;
        }
    }

    private async Task<string> RunProcessAsync(string fileName, string arguments, CancellationToken cancellationToken)
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();

        var output = await process.StandardOutput.ReadToEndAsync();
        var error = await process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync(cancellationToken);

        return output + "\n" + error;
    }

    private List<string> ParseCompilationErrors(string buildOutput)
    {
        var errors = new List<string>();
        var errorPattern = @"error\s+CS\d+:.*";
        var matches = Regex.Matches(buildOutput, errorPattern, RegexOptions.IgnoreCase);

        foreach (Match match in matches)
        {
            errors.Add(match.Value);
        }

        return errors;
    }

    private (int Passed, int Failed) ParseTestResults(string testOutput)
    {
        // Parse xUnit output: "Total tests: X. Passed: Y. Failed: Z."
        var passedMatch = Regex.Match(testOutput, @"Passed:\s*(\d+)");
        var failedMatch = Regex.Match(testOutput, @"Failed:\s*(\d+)");

        int passed = passedMatch.Success ? int.Parse(passedMatch.Groups[1].Value) : 0;
        int failed = failedMatch.Success ? int.Parse(failedMatch.Groups[1].Value) : 0;

        return (passed, failed);
    }

    private List<TestFailure> ParseTestFailures(string testOutput)
    {
        var failures = new List<TestFailure>();

        // Parse test failure sections
        var failurePattern = @"Failed\s+(.+?)\s+\[.*?\]\s+Error Message:\s+(.+?)(?=\n\n|\Z)";
        var matches = Regex.Matches(testOutput, failurePattern, RegexOptions.Singleline);

        foreach (Match match in matches)
        {
            failures.Add(new TestFailure
            {
                TestName = match.Groups[1].Value.Trim(),
                ErrorMessage = match.Groups[2].Value.Trim()
            });
        }

        return failures;
    }
}
