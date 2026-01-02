using AICompanion.App.Models;

namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service for managing Q&A training responses.
/// </summary>
public interface IQaService
{
    /// <summary>
    /// Find a matching response for user input.
    /// </summary>
    /// <param name="userInput">The user's message</param>
    /// <returns>Best matching response or null if no match</returns>
    Task<QaResponse?> FindMatchAsync(string userInput);

    /// <summary>
    /// Get all active responses.
    /// </summary>
    Task<IEnumerable<QaResponse>> GetAllAsync();

    /// <summary>
    /// Add a new Q&A response.
    /// </summary>
    Task<QaResponse> AddAsync(string keywords, string response, string? questionExample = null, string? category = null, int priority = 0);

    /// <summary>
    /// Update an existing response.
    /// </summary>
    Task<bool> UpdateAsync(int id, string keywords, string response, string? questionExample = null, string? category = null, int priority = 0);

    /// <summary>
    /// Delete a response.
    /// </summary>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Toggle active status.
    /// </summary>
    Task<bool> ToggleActiveAsync(int id);
}
