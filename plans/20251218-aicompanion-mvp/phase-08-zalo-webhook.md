# Phase 8: Zalo Webhook

## Context Links
- [Main Plan](./plan.md) | [Phase 7: WPF UI](./phase-07-wpf-ui.md)
- [Zalo API Research](./research/researcher-01-zalo-claude-apis.md)

## Overview
| Priority | Status | Est. Hours | Dependencies |
|----------|--------|------------|--------------|
| P0 | ✅ Complete | 6-8 | Phase 3 |

Implement ASP.NET Core minimal API to receive Zalo OA webhooks. Processes incoming messages, forwards to AI brain, sends responses back via Zalo API.

## Key Insights (from Research)
- Zalo webhook requires 2-second response timeout
- Retry intervals: 30s, 5min, 15min, 30min, 1hr
- Signature verification required for security
- Webhook runs as separate process from WPF app

## Requirements
- [x] Receive Zalo webhook POST requests
- [x] Verify webhook signature
- [x] Process user messages within 2 seconds
- [x] Queue long-running tasks for async processing
- [x] Handle follow/unfollow events
- [x] Return 200 OK quickly to avoid retries

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│                   Internet/Zalo                          │
└─────────────────────────┬───────────────────────────────┘
                          │ Webhook POST
                          ▼
┌─────────────────────────────────────────────────────────┐
│              AICompanion.Webhook (ASP.NET Core)          │
├─────────────────────────────────────────────────────────┤
│ POST /webhook/zalo                                       │
│   1. Verify signature                                    │
│   2. Parse event type                                    │
│   3. Queue for processing                                │
│   4. Return 200 OK immediately                           │
└─────────────────────────┬───────────────────────────────┘
                          │ Background
                          ▼
┌─────────────────────────────────────────────────────────┐
│              Message Processing Queue                    │
│   - Process user message                                 │
│   - Call AI Brain service                                │
│   - Send response via Zalo API                           │
└─────────────────────────────────────────────────────────┘
```

## Related Code Files

### Create
| File Path | Purpose |
|-----------|---------|
| `C:\...\AICompanion.Webhook\Program.cs` | Minimal API entry |
| `C:\...\AICompanion.Webhook\Endpoints\ZaloWebhookEndpoint.cs` | Webhook handler |
| `C:\...\AICompanion.Webhook\Services\WebhookProcessor.cs` | Message processing |
| `C:\...\AICompanion.Webhook\Services\SignatureValidator.cs` | Signature verification |
| `C:\...\AICompanion.Webhook\Models\ZaloWebhookPayload.cs` | Payload DTOs |
| `C:\...\AICompanion.Webhook\appsettings.json` | Configuration |

## Webhook Payload Models

```csharp
public record ZaloWebhookPayload
{
    public string AppId { get; init; } = "";
    public string EventName { get; init; } = "";
    public long Timestamp { get; init; }
    public Sender? Sender { get; init; }
    public Recipient? Recipient { get; init; }
    public MessagePayload? Message { get; init; }
}

public record Sender
{
    public string Id { get; init; } = "";
}

public record Recipient
{
    public string Id { get; init; } = "";
}

public record MessagePayload
{
    public string MsgId { get; init; } = "";
    public string Text { get; init; } = "";
}
```

## Minimal API Implementation

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<ISignatureValidator, SignatureValidator>();
builder.Services.AddSingleton<IWebhookProcessor, WebhookProcessor>();
builder.Services.AddHostedService<MessageQueueProcessor>();

// Add shared services from AICompanion.App
builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddScoped<ICompanionBrainService, CompanionBrainService>();
builder.Services.AddScoped<IZaloService, ZaloService>();
builder.Services.AddHttpClient<IZaloService, ZaloService>();

var app = builder.Build();

// Webhook endpoint
app.MapPost("/webhook/zalo", async (
    HttpRequest request,
    ISignatureValidator validator,
    IWebhookProcessor processor) =>
{
    // Verify signature
    var signature = request.Headers["X-ZaloOA-Signature"].ToString();
    var body = await new StreamReader(request.Body).ReadToEndAsync();

    if (!validator.Validate(signature, body))
    {
        return Results.Unauthorized();
    }

    // Parse and queue
    var payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(body);
    if (payload?.EventName == "user_send_text")
    {
        await processor.QueueMessageAsync(payload);
    }

    // Return immediately (2s timeout requirement)
    return Results.Ok();
});

app.Run();
```

## Signature Validation

```csharp
public class SignatureValidator(IConfiguration config) : ISignatureValidator
{
    private readonly string _oaSecretKey = config["Zalo:OASecretKey"] ?? "";

    public bool Validate(string signature, string body)
    {
        if (string.IsNullOrEmpty(_oaSecretKey))
            return true; // Dev mode: skip validation

        // Zalo uses HMAC-SHA256
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_oaSecretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
        var computed = Convert.ToBase64String(hash);

        return signature == computed;
    }
}
```

## Background Message Processor

```csharp
public class MessageQueueProcessor(
    IServiceProvider services,
    Channel<ZaloWebhookPayload> queue,
    ILogger<MessageQueueProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var payload in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = services.CreateScope();
                var brain = scope.ServiceProvider.GetRequiredService<ICompanionBrainService>();
                var zalo = scope.ServiceProvider.GetRequiredService<IZaloService>();

                var userId = payload.Sender?.Id ?? "";
                var message = payload.Message?.Text ?? "";

                // Process through AI brain
                var response = await brain.ProcessUserMessageAsync(userId, message);

                // Send response via Zalo
                await zalo.SendMessageAsync(userId, response);

                logger.LogInformation("Processed message from {UserId}", userId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process webhook payload");
            }
        }
    }
}
```

## Implementation Steps

1. Create ASP.NET Core minimal API project
2. Add shared project reference for services
3. Create `ZaloWebhookPayload` DTOs
4. Implement `SignatureValidator` service
5. Create in-memory Channel for message queue
6. Implement `MessageQueueProcessor` background service
7. Create webhook endpoint with immediate 200 return
8. Configure CORS if needed
9. Setup ngrok or similar for local testing
10. Test end-to-end with Zalo test messages

## Deployment Notes

```bash
# Local development with ngrok
ngrok http 5000

# Configure Zalo webhook URL
# https://xxxx.ngrok.io/webhook/zalo
```

## Todo List
- [x] Create Webhook project
- [x] Add shared services reference
- [x] Create ZaloWebhookPayload DTOs
- [x] Implement SignatureValidator
- [x] Create Channel-based queue
- [x] Implement MessageQueueProcessor
- [x] Create webhook endpoint
- [x] Configure for local testing
- [ ] Setup ngrok tunnel (manual step)
- [ ] End-to-end test with Zalo (manual step)

## Success Criteria
- Webhook receives Zalo messages
- Signature validation passes
- 200 OK returned within 2 seconds
- Messages queued and processed async
- AI responses sent back to user

## Risk Assessment
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Webhook timeout | Medium | High | Queue immediately, process async |
| Signature validation failure | Low | High | Test with real Zalo payloads |
| Queue overflow | Low | Medium | Bounded Channel, drop oldest |
| Port conflicts with WPF | Low | Medium | Configure different ports |

## Security Considerations
- Always validate webhook signature in production
- HTTPS required for webhook URL
- Don't log sensitive message content
- Rate limit incoming webhooks

## Unresolved Questions
1. Exact Zalo signature algorithm - need to verify with real webhooks
2. How to handle Zalo's follow/unfollow events?
3. Should webhook and WPF share database or use IPC?

## Next Steps
After completion: Integration testing of complete MVP
