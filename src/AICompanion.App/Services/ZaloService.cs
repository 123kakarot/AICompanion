using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

/// <summary>
/// Zalo OA messaging service implementation.
/// Handles sending messages to Zalo users via the Official Account API.
/// </summary>
public class ZaloService : IZaloService
{
    private readonly HttpClient _httpClient;
    private readonly IZaloTokenManager _tokenManager;
    private readonly ILogger<ZaloService> _logger;
    private const string BaseUrl = "https://openapi.zalo.me/v3.0/oa";

    public ZaloService(
        HttpClient httpClient,
        IZaloTokenManager tokenManager,
        ILogger<ZaloService> logger)
    {
        _httpClient = httpClient;
        _tokenManager = tokenManager;
        _logger = logger;
    }

    public async Task<bool> SendMessageAsync(string userId, string message)
    {
        try
        {
            await _tokenManager.EnsureValidTokenAsync();

            var payload = new
            {
                recipient = new { user_id = userId },
                message = new { text = message }
            };

            var request = CreateRequest(HttpMethod.Post, $"{BaseUrl}/message/cs", payload);
            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Zalo send message failed: {StatusCode} - {Error}", response.StatusCode, error);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<ZaloApiResponse>();
            if (result?.Error != 0)
            {
                _logger.LogError("Zalo API error: {Error} - {Message}", result?.Error, result?.Message);
                return false;
            }

            _logger.LogDebug("Message sent to Zalo user {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending Zalo message to {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> SendTemplateMessageAsync(string userId, ZaloTemplate template)
    {
        try
        {
            await _tokenManager.EnsureValidTokenAsync();

            var payload = new
            {
                recipient = new { user_id = userId },
                message = new
                {
                    attachment = new
                    {
                        type = "template",
                        payload = new
                        {
                            template_type = "request_user_info",
                            elements = new[]
                            {
                                new
                                {
                                    template_id = template.TemplateId,
                                    language = "VI"
                                }
                            }
                        }
                    }
                }
            };

            var request = CreateRequest(HttpMethod.Post, $"{BaseUrl}/message/template", payload);
            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Zalo template message failed: {StatusCode} - {Error}", response.StatusCode, error);
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<ZaloApiResponse>();
            if (result?.Error != 0)
            {
                _logger.LogError("Zalo API error: {Error} - {Message}", result?.Error, result?.Message);
                return false;
            }

            _logger.LogDebug("Template message sent to Zalo user {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending Zalo template message to {UserId}", userId);
            return false;
        }
    }

    public async Task RefreshTokenIfNeededAsync()
    {
        await _tokenManager.EnsureValidTokenAsync();
    }

    public bool IsTokenValid()
    {
        return !_tokenManager.IsTokenExpired();
    }

    private HttpRequestMessage CreateRequest<T>(HttpMethod method, string url, T payload)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenManager.AccessToken);
        request.Content = JsonContent.Create(payload, options: new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });
        return request;
    }

    private class ZaloApiResponse
    {
        public int Error { get; set; }
        public string? Message { get; set; }
    }
}
