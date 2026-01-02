using AICompanion.CodeGen.Models;

namespace AICompanion.CodeGen.Interfaces;

/// <summary>
/// Generates comprehensive tests for generated code
/// </summary>
public interface ITestGenerator
{
    /// <summary>
    /// Generates unit and integration tests for code
    /// </summary>
    /// <param name="generatedCode">The code to generate tests for</param>
    /// <param name="requirements">Original requirements</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Generated test files</returns>
    Task<List<GeneratedFile>> GenerateTestsAsync(
        GeneratedCode generatedCode,
        CodeRequirements requirements,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates unit tests for a specific file
    /// </summary>
    /// <param name="file">File to generate tests for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Generated test file</returns>
    Task<GeneratedFile> GenerateUnitTestsAsync(
        GeneratedFile file,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates integration tests
    /// </summary>
    /// <param name="generatedCode">Generated code</param>
    /// <param name="requirements">Requirements</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Integration test files</returns>
    Task<List<GeneratedFile>> GenerateIntegrationTestsAsync(
        GeneratedCode generatedCode,
        CodeRequirements requirements,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates test data and fixtures
    /// </summary>
    /// <param name="requirements">Requirements</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Test data files</returns>
    Task<List<GeneratedFile>> GenerateTestDataAsync(
        CodeRequirements requirements,
        CancellationToken cancellationToken = default);
}
