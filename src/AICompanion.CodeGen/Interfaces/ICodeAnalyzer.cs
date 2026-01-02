using AICompanion.CodeGen.Models;

namespace AICompanion.CodeGen.Interfaces;

/// <summary>
/// Analyzes task descriptions and extracts code requirements
/// </summary>
public interface ICodeAnalyzer
{
    /// <summary>
    /// Analyzes a task and determines coding requirements
    /// </summary>
    /// <param name="taskDescription">The task description to analyze</param>
    /// <param name="taskId">The task identifier</param>
    /// <param name="workerId">The worker who will execute the task</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Analyzed code requirements</returns>
    Task<CodeRequirements> AnalyzeTaskAsync(
        string taskDescription,
        int taskId,
        int workerId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates if requirements are complete and implementable
    /// </summary>
    /// <param name="requirements">Requirements to validate</param>
    /// <returns>True if requirements are valid</returns>
    bool ValidateRequirements(CodeRequirements requirements);

    /// <summary>
    /// Enriches requirements with project context
    /// </summary>
    /// <param name="requirements">Requirements to enrich</param>
    /// <param name="projectPath">Path to the project</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Enriched requirements</returns>
    Task<CodeRequirements> EnrichWithProjectContextAsync(
        CodeRequirements requirements,
        string projectPath,
        CancellationToken cancellationToken = default);
}
