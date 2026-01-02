using AICompanion.API.Hubs;
using AICompanion.Core.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/api-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AICompanion API", Version = "v1" });
});

// Add SignalR for real-time communication
builder.Services.AddSignalR();

// Add CORS for cross-platform clients
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });

    options.AddPolicy("SignalR", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Add AICompanion Core services
builder.Services.AddAICompanionCore(builder.Configuration);

// Add HttpClient for external API calls
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Map SignalR hubs
app.MapHub<ChatHub>("/hubs/chat").RequireCors("SignalR");
app.MapHub<CodeHub>("/hubs/code").RequireCors("SignalR");

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

// API info endpoint
app.MapGet("/", () => Results.Ok(new
{
    Name = "AICompanion API",
    Version = "1.0.0",
    Description = "AI-powered development assistant API",
    Endpoints = new
    {
        Chat = "/api/chat",
        Code = "/api/code",
        Memory = "/api/memory",
        Hubs = new[] { "/hubs/chat", "/hubs/code" }
    }
}));

app.Run();
