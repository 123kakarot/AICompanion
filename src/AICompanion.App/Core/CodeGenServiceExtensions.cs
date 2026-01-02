using AICompanion.App.Services;
using AICompanion.CodeGen.Interfaces;
using AICompanion.CodeGen.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace AICompanion.App.Core;

/// <summary>
/// Service registration for CodeGen and autonomous execution services
/// </summary>
public static class CodeGenServiceExtensions
{
    /// <summary>
    /// Registers all autonomous code execution services
    /// </summary>
    public static IServiceCollection AddCodeGenServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Get Gemini API configuration
        var geminiApiKey = configuration["Gemini:ApiKey"]
            ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
            ?? throw new InvalidOperationException("Gemini API key not configured");

        var geminiModel = configuration["Gemini:Model"] ?? "gemini-2.0-flash";

        // Register HttpClientFactory
        services.AddHttpClient();

        // Register CodeGen services
        services.AddTransient<ICodeAnalyzer>(sp =>
            new TaskAnalyzer(
                sp.GetRequiredService<ILogger<TaskAnalyzer>>(),
                sp.GetRequiredService<IHttpClientFactory>(),
                geminiApiKey,
                geminiModel));

        services.AddTransient<ICodeGenerator>(sp =>
            new GeminiCodeGenerator(
                sp.GetRequiredService<ILogger<GeminiCodeGenerator>>(),
                sp.GetRequiredService<IHttpClientFactory>(),
                geminiApiKey,
                geminiModel));

        services.AddTransient<ITestGenerator>(sp =>
            new TestGenerator(
                sp.GetRequiredService<ILogger<TestGenerator>>(),
                sp.GetRequiredService<IHttpClientFactory>(),
                geminiApiKey,
                geminiModel));

        services.AddTransient<ICodeValidator, CodeValidator>();

        services.AddTransient<GitManager>();
        services.AddTransient<PullRequestCreator>();

        // Register orchestration services
        services.AddScoped<CodeExecutionCoordinator>();
        services.AddScoped<AiTeamLeaderService>();

        return services;
    }
}
