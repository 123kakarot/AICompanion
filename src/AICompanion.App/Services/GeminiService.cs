using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace AICompanion.App.Services;

/// <summary>
/// Google Gemini API service implementation.
/// </summary>
public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GeminiService> _logger;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiService(
        IHttpClientFactory httpClientFactory,
        IConfiguration config,
        ILogger<GeminiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(30); // Set 30 second timeout
        _logger = logger;

        _apiKey = config["Gemini:ApiKey"]
            ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
            ?? throw new InvalidOperationException("Gemini API key not configured");

        _model = config["Gemini:Model"] ?? "gemini-1.5-flash";
        _logger.LogInformation("GeminiService initialized with model: {Model}", _model);
    }

    public async Task<string> GetCompletionAsync(string systemPrompt, IEnumerable<ChatMessage> messages)
    {
        // Build contents array for Gemini
        var contents = new List<object>();

        // Add system prompt as first user message
        contents.Add(new
        {
            role = "user",
            parts = new[] { new { text = $"System Instructions: {systemPrompt}" } }
        });
        contents.Add(new
        {
            role = "model",
            parts = new[] { new { text = "Understood. I will follow these instructions." } }
        });

        // Add conversation history
        foreach (var msg in messages)
        {
            contents.Add(new
            {
                role = msg.IsUser ? "user" : "model",
                parts = new[] { new { text = msg.Content } }
            });
        }

        // Build request
        var requestBody = new
        {
            contents = contents,
            generationConfig = new
            {
                temperature = 0.7,
                maxOutputTokens = 2048
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        _logger.LogInformation("Sending request to Gemini API (1 request per question)");

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, requestBody);

            // Handle rate limiting - NO RETRIES, just inform user
            if ((int)response.StatusCode == 429)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Rate limit hit (429). No retries - user must wait.");

                // Check if quota or rate limit
                if (errorContent.Contains("quota") || errorContent.Contains("RESOURCE_EXHAUSTED"))
                {
                    throw new HttpRequestException(
                        "⏱️ Daily quota exhausted. Get new API key or wait until 7 AM (Vietnam) for reset. " +
                        "Check usage: https://ai.dev/usage");
                }
                else
                {
                    throw new HttpRequestException(
                        "⏱️ Rate limit: 15 requests/minute exceeded. Wait 1 minute before trying again.");
                }
            }

            // Log response status
            _logger.LogDebug("Gemini API response status: {StatusCode}", response.StatusCode);

            // Check for error responses before parsing
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError(
                    "Gemini API returned error {StatusCode}: {Error}",
                    response.StatusCode, errorContent);
                throw new HttpRequestException(
                    $"Gemini API error ({response.StatusCode}): {errorContent}");
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            _logger.LogDebug("Gemini API response: {Response}", responseJson.Substring(0, Math.Min(200, responseJson.Length)));

            var jsonDoc = JsonDocument.Parse(responseJson);

            // Extract text from response
            var text = jsonDoc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? string.Empty;

            _logger.LogInformation("Gemini response received: {Length} chars (1 request completed)", text.Length);
            return text;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Gemini API (no retries)");
            throw;
        }
    }

    public async Task<string> GetSimpleResponseAsync(string prompt)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatMessage.UserRole, prompt)
        };

        return await GetCompletionAsync("You are a helpful assistant.", messages);
    }
}
