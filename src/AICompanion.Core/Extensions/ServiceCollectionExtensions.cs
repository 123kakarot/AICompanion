using AICompanion.Core.Interfaces;
using AICompanion.Core.Services;
using AICompanion.Core.Services.AI;
using AICompanion.Core.Services.CodeAnalysis;
using AICompanion.Core.Services.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AICompanion.Core.Extensions;

/// <summary>
/// Extension methods for registering Core services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Add all AICompanion Core services to the DI container.
    /// </summary>
    public static IServiceCollection AddAICompanionCore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configure AI service options
        services.Configure<AIServiceOptions>(options =>
        {
            options.ApiKey = configuration["Claude:ApiKey"]
                ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
                ?? string.Empty;
            options.Model = configuration["Claude:Model"] ?? "claude-sonnet-4-20250514";
            options.MaxTokens = configuration.GetValue("Claude:MaxTokens", 4096);
            options.Temperature = configuration.GetValue("Claude:Temperature", 0.7);
        });

        // Register core services
        services.AddSingleton<IAIService, ClaudeAIService>();
        services.AddSingleton<ICodeAnalysisService, CodeAnalysisService>();
        services.AddSingleton<IMemoryService, InMemoryMemoryService>();
        services.AddSingleton<IToolExecutionService, ToolExecutionService>();

        return services;
    }

    /// <summary>
    /// Add AI service with custom options.
    /// </summary>
    public static IServiceCollection AddAIService(
        this IServiceCollection services,
        Action<AIServiceOptions> configureOptions)
    {
        services.Configure(configureOptions);
        services.AddSingleton<IAIService, ClaudeAIService>();
        return services;
    }

    /// <summary>
    /// Add code analysis service.
    /// </summary>
    public static IServiceCollection AddCodeAnalysis(this IServiceCollection services)
    {
        services.AddSingleton<ICodeAnalysisService, CodeAnalysisService>();
        return services;
    }

    /// <summary>
    /// Add memory service (in-memory implementation).
    /// </summary>
    public static IServiceCollection AddMemoryService(this IServiceCollection services)
    {
        services.AddSingleton<IMemoryService, InMemoryMemoryService>();
        return services;
    }

    /// <summary>
    /// Add tool execution service.
    /// </summary>
    public static IServiceCollection AddToolExecution(this IServiceCollection services)
    {
        services.AddSingleton<IToolExecutionService, ToolExecutionService>();
        return services;
    }
}
