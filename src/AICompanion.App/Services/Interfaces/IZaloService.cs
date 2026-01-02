namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Service interface for Zalo OA messaging.
/// </summary>
public interface IZaloService
{
    /// <summary>
    /// Send text message to Zalo user.
    /// </summary>
    /// <param name="userId">Zalo user ID.</param>
    /// <param name="message">Message text.</param>
    /// <returns>True if sent successfully.</returns>
    Task<bool> SendMessageAsync(string userId, string message);

    /// <summary>
    /// Send template message to Zalo user.
    /// </summary>
    Task<bool> SendTemplateMessageAsync(string userId, ZaloTemplate template);

    /// <summary>
    /// Refresh token if close to expiry.
    /// </summary>
    Task RefreshTokenIfNeededAsync();

    /// <summary>
    /// Check if current token is valid.
    /// </summary>
    bool IsTokenValid();
}

/// <summary>
/// Token manager interface for Zalo OAuth tokens.
/// </summary>
public interface IZaloTokenManager
{
    string? AccessToken { get; }
    DateTime? ExpiresAt { get; }

    Task EnsureValidTokenAsync();
    Task<bool> RefreshTokenAsync();
    bool IsTokenExpired();
}

/// <summary>
/// Zalo template message configuration.
/// </summary>
public class ZaloTemplate
{
    public string TemplateId { get; set; } = string.Empty;
    public Dictionary<string, string> Data { get; set; } = new();
}
