using AICompanion.CodeGen.Models;

namespace AICompanion.CodeGen.Interfaces;

/// <summary>
/// Generates code based on analyzed requirements
/// </summary>
public interface ICodeGenerator
{
    /// <summary>
    /// Generates code files based on requirements
    /// </summary>
    /// <param name="requirements">Code requirements</param>
    /// <param name="workerContext">Worker-specific context and preferences</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Generated code with all files</returns>
    Task<GeneratedCode> GenerateCodeAsync(
        CodeRequirements requirements,
        Dictionary<string, object>? workerContext = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a specific file type
    /// </summary>
    /// <param name="fileType">Type of file to generate (Controller, Service, etc.)</param>
    /// <param name="requirements">Code requirements</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Generated file</returns>
    Task<GeneratedFile> GenerateFileAsync(
        string fileType,
        CodeRequirements requirements,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Attempts to fix compilation errors in generated code
    /// </summary>
    /// <param name="generatedCode">Code with compilation errors</param>
    /// <param name="errors">List of compilation errors</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Fixed code</returns>
    Task<GeneratedCode> FixCompilationErrorsAsync(
        GeneratedCode generatedCode,
        List<string> errors,
        CancellationToken cancellationToken = default);
}
