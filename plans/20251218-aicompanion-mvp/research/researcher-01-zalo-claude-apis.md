# Zalo OA & Claude API Research
**Date:** 2025-12-18 | **Project:** AICompanion C# Application

---

## 1. Zalo OA Official Account API

### Authentication & Token Management
- **Access Token:** 1-hour validity, obtained via OAuth 2.0 at `https://oauth.zaloapp.com/v4/oa/access_token`
- **Refresh Token:** 3-month validity, single-use only. Expires if OA unused 3+ months
- **Bearer Token:** Pass as Authorization header in API calls
- **Token Endpoint:** POST with `application/x-www-form-urlencoded` content type

### API Endpoints
- **Send Message:** `https://openapi.zalo.me/v2.0/oa/message` (POST)
- **Supported Message Types:** Text, image, attachment, template (list, media, request_user_info)
- **Message Parameters:** `access_token`, `recipient` (user_id/message_id), `message` object

### Webhook Configuration
- **Webhook Retry Strategy:** 2-second response timeout required
- **Automatic Retries:** 30s, 5min, 15min, 30min, 1hr intervals if no response
- **Message Types:** User messages, follow/unfollow events, interactions
- **Signature Verification:** Required for security validation

### Rate Limits & Performance
- **Rate Limit:** ~10 requests/second per OA
- **SDK Availability:** Java, PHP, Node.js, Python official SDKs (NO official C# SDK)
- **C# Integration:** Use REST API directly via HttpClient or 3rd-party wrappers

### C# Integration Pattern (REST API)
```csharp
using HttpClient client = new();
client.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", accessToken);

var payload = new
{
    recipient = new { user_id = userId },
    message = new { text = "Hello from AICompanion" }
};

var content = JsonContent.Create(payload);
var response = await client.PostAsync(
    "https://openapi.zalo.me/v2.0/oa/message",
    content
);
```

---

## 2. Claude (Anthropic) API

### Official C# SDK
- **Package:** `Anthropic` (official, currently in beta)
- **NuGet:** `dotnet add package Anthropic`
- **Requirement:** .NET 8.0+
- **Status:** Beta, production-ready with backwards compatibility caveats
- **Repository:** [anthropics/anthropic-sdk-csharp](https://github.com/anthropics/anthropic-sdk-csharp)

### Alternative C# Options
1. **Anthropic.SDK (tghamm):** NetStandard 2.0, .NET 6/8/9 compatible, streaming support
2. **Claudia (Cysharp):** Auto-generated from OpenAPI spec, Unity compatible
3. **tryAGI/Anthropic:** Full OpenAPI-based generation, batch/caching support

### Authentication
- **API Key:** Set via `ANTHROPIC_API_KEY` environment variable
- **Base URL:** Configurable via `ANTHROPIC_BASE_URL` (default: https://api.anthropic.com)
- **Header:** `x-api-key: your-api-key`

### Messages API Structure
```csharp
// Official SDK example
var client = new AnthropicClient();
var response = await client.Messages.Create(new()
{
    Model = "claude-opus-4-5-20251101",
    MaxTokens = 1024,
    Messages = new[]
    {
        new Message()
        {
            Role = MessageRole.User,
            Content = "Your prompt here"
        }
    }
});
```

### Token Limits & Rate Limits (Tier 1 Baseline)
| Model | Input/Min | Output/Min | Requests/Min | Input Cost | Output Cost |
|-------|-----------|-----------|------------|-----------|------------|
| Opus 4.5 | 30K | 8K | 50 | $5/MTok | $25/MTok |
| Sonnet 4.5 | 30K | 8K | 50 | $3/MTok | $15/MTok |
| Haiku 4.5 | 50K | 10K | 50 | $0.25/MTok | $1.25/MTok |

**Scaling:** Rate limits increase with tier (Tier 4 = 4K RPM, 2M-4M ITPM for Sonnet/Opus)

### Cost Optimization
- **Prompt Caching:** Cache writes 1.25x, hits 0.1x base (5min TTL). Non-cached input counts toward ITPM
- **Batch API:** 50% discount on input/output tokens, async processing
- **Context Windows:** Standard 200K, up to 1M available (premium pricing for >200K)

### Conversation Context Management
- **Stateless API:** Always send full conversation history
- **Token Counting:** Use `model.count_tokens()` before API calls
- **Context Strategy:** Implement sliding window or summarization for long conversations

### Rate Limit Response Headers
```
anthropic-ratelimit-input-tokens-remaining: {value}
anthropic-ratelimit-output-tokens-remaining: {value}
retry-after: {seconds}
```

---

## 3. Integration Architecture

### Recommended Approach for AICompanion
1. **Zalo Webhook Receiver:** ASP.NET Core endpoint to receive Zalo messages
2. **Claude Message Processing:** Forward Zalo messages to Claude, capture response
3. **Response Handler:** Send Claude output back to Zalo via message API
4. **Token Management:** Implement Zalo token refresh logic (1hr expiry)
5. **Error Handling:** Webhook timeout (2s), rate limit backoff (10req/s Zalo, 50RPM Claude baseline)

### Conversation State Persistence
- Store conversation history per Zalo user_id in database
- Implement cost-aware batching using Batch API for non-real-time interactions
- Cache system prompts if unchanged per session

---

## Unresolved Questions

1. **Zalo C# SDK:** No official C# SDK available—confirm REST API-only approach acceptable
2. **Rate Limit Strategy:** Should AICompanion implement request queuing for Zalo (10req/s)?
3. **Token Refresh:** Auto-refresh mechanism for Zalo access token or manual intervention?
4. **Conversation Limits:** Maximum history length before cost optimization triggers?
5. **Webhook Verification:** Zalo signature validation algorithm specifics needed from docs
6. **Production Tier:** Which Claude tier baseline for MVP? (Tier 1 = $5/month minimum)

---

## Sources

- [Zalo Developer Platform](https://developers.zalo.me/docs/api/official-account-api-230)
- [Zalo OA Webhook Integration](https://developers.zalo.me/docs/api/official-account-api/webhook/)
- [Claude Official C# SDK](https://github.com/anthropics/anthropic-sdk-csharp)
- [Claude Platform Documentation](https://platform.claude.com/docs/en/api/client-sdks)
- [Claude Rate Limits & Pricing](https://platform.claude.com/docs/en/api/rate-limits)
- [Anthropic.SDK (tghamm)](https://github.com/tghamm/Anthropic.SDK)
- [Claudia by Cysharp](https://github.com/Cysharp/Claudia)
