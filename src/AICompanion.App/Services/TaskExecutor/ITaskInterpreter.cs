using AICompanion.App.Models;

namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Interprets natural language task descriptions into structured TaskInterpretation objects.
/// Uses Gemini API with fallback to keyword matching for classification.
/// </summary>
public interface ITaskInterpreter
{
    /// <summary>
    /// Interprets a task description and returns structured interpretation.
    /// </summary>
    /// <param name="description">Natural language task description</param>
    /// <param name="project">Optional project context for enhanced interpretation</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>TaskInterpretation with type, parameters, and complexity</returns>
    Task<TaskInterpretation> InterpretAsync(string description, Project? project = null, CancellationToken ct = default);
}
