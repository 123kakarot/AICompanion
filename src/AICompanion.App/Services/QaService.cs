using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace AICompanion.App.Services;

/// <summary>
/// Service for managing Q&A training responses.
/// </summary>
public partial class QaService : IQaService
{
    private readonly AppDbContext _context;
    private readonly ILogger<QaService> _logger;
    private List<QaResponse>? _cachedResponses;
    private DateTime _cacheExpiry = DateTime.MinValue;

    // Word boundary pattern for precise matching
    [GeneratedRegex(@"[\s,.!?;:'\""()\[\]{}<>]+", RegexOptions.Compiled)]
    private static partial Regex WordSeparatorRegex();

    public QaService(AppDbContext context, ILogger<QaService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<QaResponse?> FindMatchAsync(string userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput))
            return null;

        var lower = userInput.ToLowerInvariant().Trim();
        var inputWords = WordSeparatorRegex().Split(lower)
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .ToHashSet();

        // Use cache if valid
        if (_cachedResponses == null || DateTime.UtcNow > _cacheExpiry)
        {
            await RefreshCacheAsync();
        }

        // Find best matching response
        QaResponse? bestMatch = null;
        int maxScore = 0;

        foreach (var qa in _cachedResponses!)
        {
            var keywords = qa.Keywords.ToLowerInvariant()
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            int score = 0;

            foreach (var keyword in keywords)
            {
                var keywordWords = WordSeparatorRegex().Split(keyword)
                    .Where(w => !string.IsNullOrWhiteSpace(w))
                    .ToArray();

                if (keywordWords.Length > 1)
                {
                    // Multi-word phrase: check if phrase exists in input
                    if (lower.Contains(keyword))
                    {
                        // Phrase match bonus: more words = higher score
                        score += keywordWords.Length * 3;
                    }
                }
                else if (keywordWords.Length == 1)
                {
                    var word = keywordWords[0];
                    // Exact word match (word boundary)
                    if (inputWords.Contains(word))
                    {
                        score += 2;
                    }
                    // Partial match (substring) - lower score
                    else if (lower.Contains(word))
                    {
                        score += 1;
                    }
                }
            }

            // Add priority bonus
            if (score > 0)
            {
                score += qa.Priority;

                if (score > maxScore)
                {
                    maxScore = score;
                    bestMatch = qa;
                }
            }
        }

        if (bestMatch != null)
        {
            _logger.LogDebug("QA match found: {Keywords} with score {Score}", bestMatch.Keywords, maxScore);
        }

        return bestMatch;
    }

    public async Task<IEnumerable<QaResponse>> GetAllAsync()
    {
        return await _context.QaResponses
            .OrderByDescending(q => q.Priority)
            .ThenBy(q => q.Category)
            .ToListAsync();
    }

    public async Task<QaResponse> AddAsync(string keywords, string response, string? questionExample = null, string? category = null, int priority = 0)
    {
        var qa = new QaResponse
        {
            Keywords = keywords,
            Response = response,
            QuestionExample = questionExample,
            Category = category,
            Priority = priority,
            IsActive = true
        };

        _context.QaResponses.Add(qa);
        await _context.SaveChangesAsync();

        InvalidateCache();
        _logger.LogInformation("Added QA response: {Keywords}", keywords);

        return qa;
    }

    public async Task<bool> UpdateAsync(int id, string keywords, string response, string? questionExample = null, string? category = null, int priority = 0)
    {
        var qa = await _context.QaResponses.FindAsync(id);
        if (qa == null)
            return false;

        qa.Keywords = keywords;
        qa.Response = response;
        qa.QuestionExample = questionExample;
        qa.Category = category;
        qa.Priority = priority;

        await _context.SaveChangesAsync();
        InvalidateCache();

        _logger.LogInformation("Updated QA response {Id}", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var qa = await _context.QaResponses.FindAsync(id);
        if (qa == null)
            return false;

        _context.QaResponses.Remove(qa);
        await _context.SaveChangesAsync();
        InvalidateCache();

        _logger.LogInformation("Deleted QA response {Id}", id);
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var qa = await _context.QaResponses.FindAsync(id);
        if (qa == null)
            return false;

        qa.IsActive = !qa.IsActive;
        await _context.SaveChangesAsync();
        InvalidateCache();

        _logger.LogInformation("Toggled QA response {Id} active: {IsActive}", id, qa.IsActive);
        return true;
    }

    private async Task RefreshCacheAsync()
    {
        _cachedResponses = await _context.QaResponses
            .Where(q => q.IsActive)
            .OrderByDescending(q => q.Priority)
            .ToListAsync();

        _cacheExpiry = DateTime.UtcNow.AddMinutes(5);
        _logger.LogDebug("QA cache refreshed with {Count} responses", _cachedResponses.Count);
    }

    private void InvalidateCache()
    {
        _cacheExpiry = DateTime.MinValue;
    }
}
