using System.Net.Http;
using System.Net.Http.Json;
using AICompanion.App.Data;
using AICompanion.App.Models;
using AICompanion.App.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Manages Zalo OA OAuth tokens with auto-refresh capability.
/// Tokens are refreshed 5 minutes before expiry to prevent failures.
/// </summary>
public class ZaloTokenManager : IZaloTokenManager
{
    private readonly AppDbContext _dbContext;
    private readonly HttpClient _httpClient;
    private readonly ILogger<ZaloTokenManager> _logger;
    private readonly string _appId;
    private readonly string _secretKey;
    private const string TokenUrl = "https://oauth.zaloapp.com/v4/oa/access_token";

    private ZaloToken? _cachedToken;

    public string? AccessToken => _cachedToken?.AccessToken;
    public DateTime? ExpiresAt => _cachedToken?.ExpiresAt;

    public ZaloTokenManager(
        AppDbContext dbContext,
        HttpClient httpClient,
        IConfiguration config,
        ILogger<ZaloTokenManager> logger)
    {
        _dbContext = dbContext;
        _httpClient = httpClient;
        _logger = logger;

        _appId = config["Zalo:AppId"]
            ?? Environment.GetEnvironmentVariable("ZALO_APP_ID")
            ?? string.Empty;

        _secretKey = config["Zalo:SecretKey"]
            ?? Environment.GetEnvironmentVariable("ZALO_SECRET_KEY")
            ?? string.Empty;
    }

    public bool IsTokenExpired()
    {
        return _cachedToken == null || _cachedToken.IsExpired;
    }

    public async Task EnsureValidTokenAsync()
    {
        // Load token from DB if not cached
        _cachedToken ??= await _dbContext.ZaloTokens
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();

        if (_cachedToken == null)
        {
            _logger.LogWarning("No Zalo token found in database. Initial token must be set manually.");
            throw new InvalidOperationException("Zalo token not configured. Please complete OAuth flow first.");
        }

        // Refresh if expired or expiring soon
        if (_cachedToken.IsExpiringSoon)
        {
            _logger.LogInformation("Zalo token expiring soon, refreshing...");
            await RefreshTokenAsync();
        }
    }

    public async Task<bool> RefreshTokenAsync()
    {
        if (_cachedToken == null)
        {
            _logger.LogError("Cannot refresh token: no existing token found");
            return false;
        }

        if (string.IsNullOrEmpty(_appId) || string.IsNullOrEmpty(_secretKey))
        {
            _logger.LogError("Zalo AppId or SecretKey not configured");
            return false;
        }

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, TokenUrl);
            request.Headers.Add("secret_key", _secretKey);

            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["refresh_token"] = _cachedToken.RefreshToken,
                ["app_id"] = _appId,
                ["grant_type"] = "refresh_token"
            });
            request.Content = content;

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to refresh Zalo token: {StatusCode}", response.StatusCode);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<ZaloTokenResponse>();
            if (result == null || string.IsNullOrEmpty(result.AccessToken))
            {
                _logger.LogError("Invalid token response from Zalo");
                return false;
            }

            // Update token in DB
            _cachedToken.AccessToken = result.AccessToken;
            _cachedToken.RefreshToken = result.RefreshToken ?? _cachedToken.RefreshToken;
            _cachedToken.ExpiresAt = DateTime.UtcNow.AddSeconds(result.ExpiresIn);
            _cachedToken.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Zalo token refreshed successfully, expires at {ExpiresAt}", _cachedToken.ExpiresAt);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing Zalo token");
            return false;
        }
    }

    /// <summary>
    /// Manually set initial token from OAuth callback.
    /// Call this after completing the Zalo OAuth flow.
    /// </summary>
    public async Task SetInitialTokenAsync(string accessToken, string refreshToken, int expiresIn)
    {
        var token = await _dbContext.ZaloTokens.FirstOrDefaultAsync();
        if (token == null)
        {
            token = new ZaloToken();
            _dbContext.ZaloTokens.Add(token);
        }

        token.AccessToken = accessToken;
        token.RefreshToken = refreshToken;
        token.ExpiresAt = DateTime.UtcNow.AddSeconds(expiresIn);

        await _dbContext.SaveChangesAsync();
        _cachedToken = token;

        _logger.LogInformation("Initial Zalo token set, expires at {ExpiresAt}", token.ExpiresAt);
    }

    private class ZaloTokenResponse
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
    }
}
