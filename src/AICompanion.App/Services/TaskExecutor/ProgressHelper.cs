namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Helper class for smooth, incremental progress reporting.
/// Provides realistic progress updates that increment gradually (1%, 2%, 3%...).
/// </summary>
public static class ProgressHelper
{
    /// <summary>
    /// Reports smooth progress from startPercent to endPercent with small delays.
    /// </summary>
    /// <param name="reporter">Progress reporter</param>
    /// <param name="workerId">Worker ID (use 0 if using WorkerProgressReporter wrapper)</param>
    /// <param name="message">Progress message</param>
    /// <param name="startPercent">Starting percentage</param>
    /// <param name="endPercent">Ending percentage</param>
    /// <param name="delayMs">Delay between each percent (default 50ms for smooth animation)</param>
    /// <param name="ct">Cancellation token</param>
    public static async Task ReportSmoothProgressAsync(
        this IProgressReporter reporter,
        int workerId,
        string message,
        int startPercent,
        int endPercent,
        int delayMs = 50,
        CancellationToken ct = default)
    {
        for (int i = startPercent; i <= endPercent; i++)
        {
            if (ct.IsCancellationRequested)
                break;

            reporter.ReportProgress(workerId, message, i);

            if (i < endPercent) // Don't delay after last update
                await Task.Delay(delayMs, ct);
        }
    }

    /// <summary>
    /// Reports progress incrementally based on item count.
    /// Useful for loops where you want to show progress per item.
    /// </summary>
    /// <param name="reporter">Progress reporter</param>
    /// <param name="workerId">Worker ID</param>
    /// <param name="messageTemplate">Message template with {current} and {total} placeholders</param>
    /// <param name="currentItem">Current item index (0-based)</param>
    /// <param name="totalItems">Total number of items</param>
    /// <param name="startPercent">Starting percentage for this phase</param>
    /// <param name="endPercent">Ending percentage for this phase</param>
    public static void ReportItemProgress(
        this IProgressReporter reporter,
        int workerId,
        string messageTemplate,
        int currentItem,
        int totalItems,
        int startPercent,
        int endPercent)
    {
        if (totalItems == 0)
            return;

        var progress = startPercent + (int)((currentItem + 1.0) / totalItems * (endPercent - startPercent));
        var message = messageTemplate
            .Replace("{current}", (currentItem + 1).ToString())
            .Replace("{total}", totalItems.ToString());

        reporter.ReportProgress(workerId, message, progress);
    }
}
