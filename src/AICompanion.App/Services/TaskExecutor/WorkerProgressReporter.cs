namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Wrapper for IProgressReporter that automatically includes the worker ID.
/// This allows executors to report progress without needing to track the worker ID.
/// </summary>
public class WorkerProgressReporter : IProgressReporter
{
    private readonly IProgressReporter _innerReporter;
    private readonly int _workerId;

    public WorkerProgressReporter(IProgressReporter innerReporter, int workerId)
    {
        _innerReporter = innerReporter;
        _workerId = workerId;
    }

    public void ReportProgress(int workerId, string message, int percentComplete = -1)
    {
        // Use the constructor's workerId, ignore the parameter
        _innerReporter.ReportProgress(_workerId, message, percentComplete);
    }

    public void ReportError(int workerId, string error)
    {
        // Use the constructor's workerId, ignore the parameter
        _innerReporter.ReportError(_workerId, error);
    }

    public void ReportCompletion(int workerId, string summary, string? outputPath = null)
    {
        // Use the constructor's workerId, ignore the parameter
        _innerReporter.ReportCompletion(_workerId, summary, outputPath);
    }
}
