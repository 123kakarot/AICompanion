using AICompanion.Core.Models;

namespace AICompanion.Core.Interfaces;

/// <summary>
/// Service for persistent memory and learning across sessions.
/// </summary>
public interface IMemoryService
{
    /// <summary>
    /// Record a problem that was encountered.
    /// </summary>
    Task<Guid> RecordProblemAsync(
        string title,
        string description,
        Dictionary<string, object>? context = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Record a solution to a problem.
    /// </summary>
    Task<Guid> RecordSolutionAsync(
        Guid problemId,
        string solution,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Record an insight or learning.
    /// </summary>
    Task<Guid> RecordInsightAsync(
        string title,
        string insight,
        List<string>? tags = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search memory using semantic similarity.
    /// </summary>
    Task<IEnumerable<MemoryEntry>> SearchMemoryAsync(
        string query,
        int limit = 10,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get relevant context for current task.
    /// </summary>
    Task<IEnumerable<MemoryEntry>> GetRelevantContextAsync(
        string currentTask,
        int limit = 5,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generate daily summary of activities and learnings.
    /// </summary>
    Task<DailySummary> GenerateDailySummaryAsync(
        DateOnly date,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get recent insights from the last N days.
    /// </summary>
    Task<IEnumerable<string>> GetRecentInsightsAsync(
        int days = 7,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get memory entry by ID.
    /// </summary>
    Task<MemoryEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update importance score of a memory entry.
    /// </summary>
    Task UpdateImportanceAsync(
        Guid id,
        decimal score,
        CancellationToken cancellationToken = default);
}
