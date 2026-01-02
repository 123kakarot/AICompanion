using System.Text.Json;
using System.Threading.Channels;
using AICompanion.App.Core;
using AICompanion.App.Data;
using AICompanion.Webhook.Models;
using AICompanion.Webhook.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/webhook-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

// Add database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string not configured");
builder.Services.AddDatabase(connectionString);

// Add shared services from AICompanion.App
builder.Services.AddAICompanionServices();

// Register message queue (bounded channel to prevent memory issues)
builder.Services.AddSingleton(Channel.CreateBounded<ZaloWebhookPayload>(
    new BoundedChannelOptions(1000)
    {
        FullMode = BoundedChannelFullMode.DropOldest
    }));

// Register webhook services
builder.Services.AddSingleton<ISignatureValidator, SignatureValidator>();
builder.Services.AddSingleton<IWebhookProcessor, WebhookProcessor>();
builder.Services.AddHostedService<MessageQueueProcessor>();

var app = builder.Build();

// Health check endpoint
app.MapGet("/", () => "AICompanion Webhook Service");

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

// Zalo webhook endpoint
app.MapPost("/webhook/zalo", async (
    HttpRequest request,
    ISignatureValidator validator,
    IWebhookProcessor processor,
    ILogger<Program> logger) =>
{
    // Read body
    request.EnableBuffering();
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    // Verify signature
    var signature = request.Headers["X-ZaloOA-Signature"].ToString();
    if (!validator.Validate(signature, body))
    {
        logger.LogWarning("Invalid webhook signature");
        return Results.Unauthorized();
    }

    // Parse payload
    ZaloWebhookPayload? payload;
    try
    {
        payload = JsonSerializer.Deserialize<ZaloWebhookPayload>(body);
    }
    catch (JsonException ex)
    {
        logger.LogError(ex, "Failed to parse webhook payload");
        return Results.BadRequest();
    }

    if (payload == null)
    {
        logger.LogWarning("Empty webhook payload");
        return Results.BadRequest();
    }

    logger.LogInformation(
        "Received webhook: {EventName} from {SenderId}",
        payload.EventName,
        payload.Sender?.Id ?? "unknown");

    // Handle different event types
    switch (payload.EventName)
    {
        case ZaloEventTypes.UserSendText:
            await processor.QueueMessageAsync(payload);
            break;

        case ZaloEventTypes.Follow:
            var followerId = payload.Follower?.Id ?? payload.Sender?.Id ?? "";
            await processor.HandleFollowAsync(followerId);
            break;

        case ZaloEventTypes.Unfollow:
            var unfollowerId = payload.Follower?.Id ?? payload.Sender?.Id ?? "";
            await processor.HandleUnfollowAsync(unfollowerId);
            break;

        case ZaloEventTypes.UserSendImage:
        case ZaloEventTypes.UserSendFile:
        case ZaloEventTypes.UserSendAudio:
        case ZaloEventTypes.UserSendVideo:
        case ZaloEventTypes.UserSendSticker:
        case ZaloEventTypes.UserSendGif:
        case ZaloEventTypes.UserSendLocation:
            logger.LogInformation(
                "Received {EventType} from {UserId} - not yet supported",
                payload.EventName,
                payload.Sender?.Id);
            break;

        default:
            logger.LogWarning("Unknown event type: {EventName}", payload.EventName);
            break;
    }

    // Return 200 immediately (Zalo requires <2 second response)
    return Results.Ok();
});

// Ensure database is created/migrated
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.Run();

// Make Program accessible for testing
public partial class Program { }
