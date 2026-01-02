using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.AspNetCore.SignalR;

namespace AICompanion.API.Hubs;

/// <summary>
/// SignalR hub for real-time code analysis and assistance.
/// </summary>
public class CodeHub : Hub
{
    private readonly ICodeAnalysisService _codeService;
    private readonly IAIService _aiService;
    private readonly IToolExecutionService _toolService;
    private readonly ILogger<CodeHub> _logger;

    public CodeHub(
        ICodeAnalysisService codeService,
        IAIService aiService,
        IToolExecutionService toolService,
        ILogger<CodeHub> logger)
    {
        _codeService = codeService;
        _aiService = aiService;
        _toolService = toolService;
        _logger = logger;
    }

    /// <summary>
    /// Analyze a file and return its structure.
    /// </summary>
    public async Task AnalyzeFile(string path)
    {
        try
        {
            var structure = await _codeService.ParseFileAsync(path);
            await Clients.Caller.SendAsync("FileAnalyzed", structure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing file: {Path}", path);
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Search for content across files.
    /// </summary>
    public async Task SearchContent(string pattern, string? filePattern = null)
    {
        try
        {
            var options = new SearchOptions { FilePattern = filePattern };
            var results = await _codeService.SearchContentAsync(pattern, options);
            await Clients.Caller.SendAsync("SearchResults", results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching content: {Pattern}", pattern);
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Get AI explanation of code.
    /// </summary>
    public async Task ExplainCode(string code, string? language = null)
    {
        try
        {
            var prompt = $"""
                Explain the following {language ?? "code"} clearly and concisely:

                ```{language}
                {code}
                ```

                Include:
                1. What the code does
                2. Key concepts used
                3. Any potential issues or improvements
                """;

            await Clients.Caller.SendAsync("ResponseStarted");

            await foreach (var chunk in _aiService.StreamCompletionAsync(
                "You are a code explanation assistant.",
                new[] { ChatMessage.User(prompt) }))
            {
                await Clients.Caller.SendAsync("ResponseChunk", chunk);
            }

            await Clients.Caller.SendAsync("ResponseComplete");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error explaining code");
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Get AI code review.
    /// </summary>
    public async Task ReviewCode(string code, string? language = null)
    {
        try
        {
            var prompt = $"""
                Review the following {language ?? "code"} for:
                1. Bugs and potential issues
                2. Security vulnerabilities
                3. Performance concerns
                4. Best practices violations
                5. Suggested improvements

                ```{language}
                {code}
                ```
                """;

            await Clients.Caller.SendAsync("ResponseStarted");

            await foreach (var chunk in _aiService.StreamCompletionAsync(
                "You are an expert code reviewer. Be thorough but constructive.",
                new[] { ChatMessage.User(prompt) }))
            {
                await Clients.Caller.SendAsync("ResponseChunk", chunk);
            }

            await Clients.Caller.SendAsync("ResponseComplete");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reviewing code");
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Analyze project structure.
    /// </summary>
    public async Task AnalyzeProject(string rootPath)
    {
        try
        {
            await Clients.Caller.SendAsync("AnalysisStarted");
            var structure = await _codeService.AnalyzeProjectAsync(rootPath);
            await Clients.Caller.SendAsync("ProjectAnalyzed", structure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing project: {Path}", rootPath);
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    /// <summary>
    /// Execute a command and return result.
    /// </summary>
    public async Task ExecuteCommand(string command, string? workingDirectory = null)
    {
        try
        {
            await Clients.Caller.SendAsync("CommandStarted", command);
            var result = await _toolService.ExecuteCommandAsync(command, workingDirectory);
            await Clients.Caller.SendAsync("CommandResult", result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing command: {Command}", command);
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }
}
