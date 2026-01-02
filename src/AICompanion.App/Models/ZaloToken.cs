namespace AICompanion.App.Models;

/// <summary>
/// Stores Zalo OA access and refresh tokens.
/// Tokens are encrypted at rest for security.
/// </summary>
public class ZaloToken : BaseEntity
{
    /// <summary>OAuth access token (encrypted).</summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>OAuth refresh token (encrypted).</summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>When the access token expires.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>Whether the token is still valid.</summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>Whether the token is about to expire (within 5 minutes).</summary>
    public bool IsExpiringSoon => DateTime.UtcNow >= ExpiresAt.AddMinutes(-5);
}
