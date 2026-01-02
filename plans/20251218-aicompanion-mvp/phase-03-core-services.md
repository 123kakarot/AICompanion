# Phase 3: Core Services

## Context Links
- [Main Plan](./plan.md) | [Phase 2: Database](./phase-02-database-models.md) | [Phase 4: Schedule](./phase-04-schedule-engine.md)
- [Zalo/Claude API Research](./research/researcher-01-zalo-claude-apis.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P0 | In Progress | 8-10 | Phase 2 |

**Review Status:** Reviewed 2025-12-18 - Implementation 70% complete, tests pending

Implement Claude AI service, Zalo OA messaging service, and Windows notification service. These are foundational services used by all features.

## Key Insights (from Research)
- Claude: Use official `Anthropic` SDK, stateless API (send full history each call)
- Zalo: REST API only (no C# SDK), 1hr token expiry, 10 req/s rate limit
- Zalo webhook: 2-second response timeout required
- Notifications: Microsoft.Toolkit.Uwp.Notifications for toast

## Requirements
- [x] Claude service sends messages and receives AI responses
- [x] Zalo service sends messages to users via OA API
- [x] Zalo token auto-refresh before expiry
- [x] Notification service shows toast notifications
- [x] All services use interface abstraction for testing

## Architecture

```
┌─────────────────────────────────────────────────────┐
│                    Services Layer                    │
├─────────────────┬─────────────────┬─────────────────┤
│  IClaudeService │  IZaloService   │ INotifyService  │
├─────────────────┼─────────────────┼─────────────────┤
│ - SendMessage   │ - SendMessage   │ - ShowToast     │
│ - GetCompletion │ - RefreshToken  │ - ShowReminder  │
│ - CountTokens   │ - ValidateToken │ - ShowError     │
└─────────────────┴─────────────────┴─────────────────┘
         │                 │                 │
         ▼                 ▼                 ▼
┌─────────────────┐ ┌─────────────────┐ ┌─────────────────┐
│ Anthropic SDK   │ │ HttpClient      │ │ ToastNotification│
│ (NuGet)         │ │ (REST API)      │ │ Manager          │
└─────────────────┘ └─────────────────┘ └─────────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\Services\Interfaces\IClaudeService.cs` | Claude interface |
| `C:\...\Services\Interfaces\IZaloService.cs` | Zalo interface |
| `C:\...\Services\Interfaces\INotificationService.cs` | Toast interface |
| `C:\...\Services\ClaudeService.cs` | Claude implementation |
| `C:\...\Services\ZaloService.cs` | Zalo implementation |
| `C:\...\Services\NotificationService.cs` | Toast implementation |
| `C:\...\Services\ZaloTokenManager.cs` | Token refresh logic |
| `C:\...\Models\Dtos\ClaudeRequest.cs` | Request DTOs |
| `C:\...\Models\Dtos\ZaloMessageDto.cs` | Zalo DTOs |

## Service Implementations

### IClaudeService
```csharp
public interface IClaudeService
{
    Task<string> GetCompletionAsync(string systemPrompt, List<ChatMessage> history);
    Task<string> GetSimpleResponseAsync(string prompt);
    int EstimateTokenCount(string text);
}
```

### ClaudeService Implementation
```csharp
public class ClaudeService(IConfiguration config, ILogger<ClaudeService> logger) : IClaudeService
{
    private readonly AnthropicClient _client = new(config["Claude:ApiKey"]);

    public async Task<string> GetCompletionAsync(string systemPrompt, List<ChatMessage> history)
    {
        var response = await _client.Messages.Create(new()
        {
            Model = "claude-sonnet-4-20250514", // Cost-effective for MVP
            MaxTokens = 1024,
            System = systemPrompt,
            Messages = history.Select(m => new Message
            {
                Role = m.IsUser ? MessageRole.User : MessageRole.Assistant,
                Content = m.Content
            }).ToArray()
        });

        return response.Content[0].Text;
    }
}
```

### IZaloService
```csharp
public interface IZaloService
{
    Task<bool> SendMessageAsync(string userId, string message);
    Task<bool> SendTemplateMessageAsync(string userId, ZaloTemplate template);
    Task RefreshTokenIfNeededAsync();
    bool IsTokenValid();
}
```

### ZaloService Implementation
```csharp
public class ZaloService(
    HttpClient http,
    IZaloTokenManager tokenManager,
    ILogger<ZaloService> logger) : IZaloService
{
    private const string BaseUrl = "https://openapi.zalo.me/v2.0/oa";

    public async Task<bool> SendMessageAsync(string userId, string message)
    {
        await tokenManager.EnsureValidTokenAsync();

        var payload = new { recipient = new { user_id = userId }, message = new { text = message } };
        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokenManager.AccessToken);

        var response = await http.PostAsJsonAsync($"{BaseUrl}/message", payload);
        return response.IsSuccessStatusCode;
    }
}
```

### INotificationService
```csharp
public interface INotificationService
{
    void ShowToast(string title, string message);
    void ShowReminder(string title, string message, string actionId);
    void ShowError(string title, string message);
}
```

## Implementation Steps

1. Create service interfaces in `Services/Interfaces/`
2. Implement `ClaudeService` using official SDK
3. Implement `ZaloTokenManager` for token refresh logic
4. Implement `ZaloService` for message sending
5. Implement `NotificationService` for toast notifications
6. Register all services in DI container
7. Add configuration sections for API keys
8. Create unit tests with mocked dependencies
9. Integration test: send test message via Claude
10. Integration test: verify Zalo token refresh

## Todo List
- [x] Create service interfaces ✓ (Completed)
- [x] Implement ClaudeService ✓ (Needs response parsing fix)
- [x] Implement ZaloTokenManager ✓ (Needs race condition fix)
- [x] Implement ZaloService ✓ (Needs input validation)
- [x] Implement NotificationService ✓ (Completed)
- [x] Register services in DI ✓ (Completed)
- [x] Configure appsettings.json ✓ (Completed)
- [ ] Unit tests for services ⚠️ REQUIRED
- [ ] Integration test Claude ⚠️ REQUIRED
- [ ] Integration test Zalo ⚠️ REQUIRED

## Success Criteria
- Claude service returns AI responses
- Zalo service sends messages to test user
- Token auto-refresh works before expiry
- Toast notifications display correctly
- All services injectable via DI

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Claude API rate limits | Low | Medium | Use Haiku for low-priority tasks |
| Zalo token expiry race | Medium | High | Refresh 5 min before expiry |
| Network failures | Medium | Medium | Retry with exponential backoff |

## Security Considerations
- API keys in environment variables, not appsettings
- Use HTTPS for all API calls
- Validate Zalo webhook signatures
- Log errors without exposing tokens

## Review Notes (2025-12-18)

**Critical Findings:**
1. Token encryption not implemented (ZaloToken model claims encrypted but stores plaintext)
2. Claude response parsing fragile (using ToString() - needs SDK verification)
3. No retry policies for network failures
4. Missing input validation in service methods
5. Token refresh race condition (no locking mechanism)

**Immediate Actions:**
1. Fix Claude response parsing - verify SDK usage
2. Add input validation to all public methods
3. Implement retry policies with Polly
4. Add semaphore lock to token refresh
5. Complete unit tests (REQUIRED by plan)
6. Complete integration tests (REQUIRED by plan)

**Full Review:** See [code-reviewer-251218-phase3-core-services.md](../reports/code-reviewer-251218-phase3-core-services.md)

## Next Steps
After fixing critical issues and completing tests: Proceed to [Phase 4: Schedule Engine](./phase-04-schedule-engine.md)
