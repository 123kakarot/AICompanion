using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace AICompanion.Core.Services.Memory;

/// <summary>
/// In-memory implementation of memory service for development/testing.
/// Production should use a database-backed implementation.
/// </summary>
public class InMemoryMemoryService : IMemoryService
{
    private readonly ConcurrentDictionary<Guid, MemoryEntry> _memories = new();
    private readonly ConcurrentDictionary<DateOnly, DailySummary> _summaries = new();
    private readonly IAIService _aiService;
    private readonly ILogger<InMemoryMemoryService> _logger;

    public InMemoryMemoryService(IAIService aiService, ILogger<InMemoryMemoryService> logger)
    {
        _aiService = aiService;
        _logger = logger;
    }

    public Task<Guid> RecordProblemAsync(
        string title,
        string description,
        Dictionary<string, object>? context = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new MemoryEntry
        {
            Type = MemoryType.Problem,
            Title = title,
            Content = description,
            Context = context,
            ImportanceScore = 0.7m
        };

        _memories[entry.Id] = entry;
        _logger.LogDebug("Recorded problem: {Title}", title);
        return Task.FromResult(entry.Id);
    }

    public Task<Guid> RecordSolutionAsync(
        Guid problemId,
        string solution,
        CancellationToken cancellationToken = default)
    {
        var entry = new MemoryEntry
        {
            Type = MemoryType.Solution,
            Title = $"Solution for {problemId}",
            Content = solution,
            Context = new Dictionary<string, object> { ["problemId"] = problemId },
            ImportanceScore = 0.8m
        };

        _memories[entry.Id] = entry;

        // Link solution to problem
        if (_memories.TryGetValue(problemId, out var problem))
        {
            problem.Context ??= new Dictionary<string, object>();
            problem.Context["solutionId"] = entry.Id;
        }

        _logger.LogDebug("Recorded solution for problem: {ProblemId}", problemId);
        return Task.FromResult(entry.Id);
    }

    public Task<Guid> RecordInsightAsync(
        string title,
        string insight,
        List<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new MemoryEntry
        {
            Type = MemoryType.Insight,
            Title = title,
            Content = insight,
            Tags = tags ?? [],
            ImportanceScore = 0.6m
        };

        _memories[entry.Id] = entry;
        _logger.LogDebug("Recorded insight: {Title}", title);
        return Task.FromResult(entry.Id);
    }

    public async Task<IEnumerable<MemoryEntry>> SearchMemoryAsync(
        string query,
        int limit = 10,
        CancellationToken cancellationToken = default)
    {
        // Simple keyword search for in-memory implementation
        var keywords = query.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var results = _memories.Values
            .Where(m => keywords.Any(k =>
                m.Title.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                m.Content.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                m.Tags.Any(t => t.Contains(k, StringComparison.OrdinalIgnoreCase))))
            .OrderByDescending(m => m.ImportanceScore)
            .ThenByDescending(m => m.CreatedAt)
            .Take(limit);

        return await Task.FromResult(results.ToList());
    }

    public async Task<IEnumerable<MemoryEntry>> GetRelevantContextAsync(
        string currentTask,
        int limit = 5,
        CancellationToken cancellationToken = default)
    {
        // Get memories relevant to the current task
        return await SearchMemoryAsync(currentTask, limit, cancellationToken);
    }

    public async Task<DailySummary> GenerateDailySummaryAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        if (_summaries.TryGetValue(date, out var existing))
            return existing;

        var dateTime = date.ToDateTime(TimeOnly.MinValue);
        var nextDay = dateTime.AddDays(1);

        var todayMemories = _memories.Values
            .Where(m => m.CreatedAt >= dateTime && m.CreatedAt < nextDay)
            .ToList();

        var problemsSolved = todayMemories.Count(m => m.Type == MemoryType.Solution);
        var insights = todayMemories.Where(m => m.Type == MemoryType.Insight).ToList();

        var summary = new DailySummary
        {
            Date = date,
            ProblemsSolved = problemsSolved,
            ConversationsCount = todayMemories.Count(m => m.Type == MemoryType.Conversation),
            KeyLearnings = insights.Select(i => i.Title).Take(5).ToList(),
            Summary = $"Solved {problemsSolved} problems, gained {insights.Count} insights."
        };

        _summaries[date] = summary;
        return await Task.FromResult(summary);
    }

    public Task<IEnumerable<string>> GetRecentInsightsAsync(
        int days = 7,
        CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(-days);

        var insights = _memories.Values
            .Where(m => m.Type == MemoryType.Insight && m.CreatedAt >= cutoff)
            .OrderByDescending(m => m.CreatedAt)
            .Select(m => m.Content)
            .Take(20);

        return Task.FromResult(insights);
    }

    public Task<MemoryEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _memories.TryGetValue(id, out var entry);
        return Task.FromResult(entry);
    }

    public Task UpdateImportanceAsync(
        Guid id,
        decimal score,
        CancellationToken cancellationToken = default)
    {
        if (_memories.TryGetValue(id, out var entry))
        {
            entry.ImportanceScore = Math.Clamp(score, 0, 1);
            entry.UpdatedAt = DateTime.UtcNow;
        }
        return Task.CompletedTask;
    }
}
