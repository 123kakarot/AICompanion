using AICompanion.CodeGen.Models;

namespace AICompanion.CodeGen.Interfaces;

/// <summary>
/// Validates generated code quality, compilation, and tests
/// </summary>
public interface ICodeValidator
{
    /// <summary>
    /// Performs complete validation of generated code
    /// </summary>
    /// <param name="generatedCode">Code to validate</param>
    /// <param name="projectPath">Path to the project</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Validation results</returns>
    Task<ValidationResult> ValidateAsync(
        GeneratedCode generatedCode,
        string projectPath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if code compiles successfully
    /// </summary>
    /// <param name="generatedCode">Code to compile</param>
    /// <param name="projectPath">Project path</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if compilation succeeded, with error messages</returns>
    Task<(bool Success, List<string> Errors)> CompileCodeAsync(
        GeneratedCode generatedCode,
        string projectPath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs tests and collects results
    /// </summary>
    /// <param name="projectPath">Project path</param>
    /// <param name="testFilter">Optional test filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Test results</returns>
    Task<(int Passed, int Failed, List<TestFailure> Failures)> RunTestsAsync(
        string projectPath,
        string? testFilter = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs security scan on code
    /// </summary>
    /// <param name="generatedCode">Code to scan</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Security issues found</returns>
    Task<List<SecurityIssue>> PerformSecurityScanAsync(
        GeneratedCode generatedCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Analyzes code quality using Roslyn analyzers
    /// </summary>
    /// <param name="generatedCode">Code to analyze</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Quality issues and score</returns>
    Task<(int Score, List<QualityIssue> Issues)> AnalyzeCodeQualityAsync(
        GeneratedCode generatedCode,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates code coverage percentage
    /// </summary>
    /// <param name="projectPath">Project path</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Coverage percentage</returns>
    Task<decimal> CalculateCodeCoverageAsync(
        string projectPath,
        CancellationToken cancellationToken = default);
}
