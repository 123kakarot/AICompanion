namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Reports task execution progress to Live Monitor for real-time updates.
/// </summary>
public interface IProgressReporter
{
    /// <summary>
    /// Reports progress update with optional percentage.
    /// </summary>
    /// <param name="workerId">AI worker ID</param>
    /// <param name="message">Progress message (e.g., "Generating Excel file...")</param>
    /// <param name="percentComplete">Progress percentage (0-100), -1 if indeterminate</param>
    void ReportProgress(int workerId, string message, int percentComplete = -1);

    /// <summary>
    /// Reports an error during task execution.
    /// </summary>
    /// <param name="workerId">AI worker ID</param>
    /// <param name="error">Error message</param>
    void ReportError(int workerId, string error);

    /// <summary>
    /// Reports task completion with summary and optional output path.
    /// </summary>
    /// <param name="workerId">AI worker ID</param>
    /// <param name="summary">Completion summary (e.g., "Excel file created successfully")</param>
    /// <param name="outputPath">Optional path to generated file</param>
    void ReportCompletion(int workerId, string summary, string? outputPath = null);
}
