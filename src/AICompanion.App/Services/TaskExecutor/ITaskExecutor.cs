using AICompanion.App.Models;
using AICompanion.App.Models.Enums;

namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Base interface for task executors that handle specific task types.
/// Each executor implementation handles one TaskType (Excel, File, Shell, Code, etc.)
/// </summary>
public interface ITaskExecutor
{
    /// <summary>
    /// The task type this executor supports.
    /// </summary>
    TaskType SupportedType { get; }

    /// <summary>
    /// Executes the task based on interpretation and reports progress.
    /// </summary>
    /// <param name="interpretation">Interpreted task with type, parameters, complexity</param>
    /// <param name="reporter">Progress reporter for real-time updates</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>TaskExecutionResult with success status, output path, and summary</returns>
    Task<TaskExecutionResult> ExecuteAsync(
        TaskInterpretation interpretation,
        IProgressReporter reporter,
        CancellationToken ct = default);
}
