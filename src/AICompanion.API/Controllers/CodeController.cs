using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace AICompanion.API.Controllers;

/// <summary>
/// REST API for code analysis operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CodeController : ControllerBase
{
    private readonly ICodeAnalysisService _codeService;
    private readonly IAIService _aiService;
    private readonly ILogger<CodeController> _logger;

    public CodeController(
        ICodeAnalysisService codeService,
        IAIService aiService,
        ILogger<CodeController> logger)
    {
        _codeService = codeService;
        _aiService = aiService;
        _logger = logger;
    }

    /// <summary>
    /// Read file content.
    /// </summary>
    [HttpGet("read")]
    public async Task<ActionResult<FileContent>> ReadFile([FromQuery] string path)
    {
        try
        {
            var content = await _codeService.ReadFileAsync(path);
            return Ok(content);
        }
        catch (FileNotFoundException)
        {
            return NotFound(new { Error = $"File not found: {path}" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading file: {Path}", path);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Search for files using glob pattern.
    /// </summary>
    [HttpGet("glob")]
    public async Task<ActionResult<IEnumerable<string>>> GlobFiles(
        [FromQuery] string pattern,
        [FromQuery] string? basePath = null)
    {
        try
        {
            var files = await _codeService.GlobFilesAsync(pattern, basePath);
            return Ok(files);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error globbing files: {Pattern}", pattern);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Search file contents.
    /// </summary>
    [HttpPost("search")]
    public async Task<ActionResult<IEnumerable<SearchResult>>> SearchContent([FromBody] SearchRequest request)
    {
        try
        {
            var options = new SearchOptions
            {
                FilePattern = request.FilePattern,
                CaseSensitive = request.CaseSensitive,
                UseRegex = request.UseRegex,
                MaxResults = request.MaxResults ?? 100
            };

            var results = await _codeService.SearchContentAsync(request.Pattern, options);
            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching content: {Pattern}", request.Pattern);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Parse and analyze file structure.
    /// </summary>
    [HttpGet("parse")]
    public async Task<ActionResult<CodeStructure>> ParseFile([FromQuery] string path)
    {
        try
        {
            var structure = await _codeService.ParseFileAsync(path);
            return Ok(structure);
        }
        catch (FileNotFoundException)
        {
            return NotFound(new { Error = $"File not found: {path}" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing file: {Path}", path);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Analyze project structure.
    /// </summary>
    [HttpGet("project")]
    public async Task<ActionResult<ProjectStructure>> AnalyzeProject([FromQuery] string path)
    {
        try
        {
            var structure = await _codeService.AnalyzeProjectAsync(path);
            return Ok(structure);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing project: {Path}", path);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Find symbols by name.
    /// </summary>
    [HttpGet("symbols")]
    public async Task<ActionResult<IEnumerable<CodeSymbol>>> FindSymbols(
        [FromQuery] string query,
        [FromQuery] string? path = null)
    {
        try
        {
            var symbols = await _codeService.FindSymbolsAsync(query, path);
            return Ok(symbols);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding symbols: {Query}", query);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Build context for AI from code.
    /// </summary>
    [HttpPost("context")]
    public async Task<ActionResult<CodeContext>> BuildContext([FromBody] ContextRequest request)
    {
        try
        {
            var context = await _codeService.BuildContextAsync(
                request.Query,
                request.RootPath,
                request.MaxTokens ?? 4000);
            return Ok(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error building context: {Query}", request.Query);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Get AI explanation of code.
    /// </summary>
    [HttpPost("explain")]
    public async Task<ActionResult<CodeExplanation>> ExplainCode([FromBody] ExplainRequest request)
    {
        try
        {
            var prompt = $"""
                Explain this {request.Language ?? "code"} clearly:

                ```{request.Language}
                {request.Code}
                ```

                Provide:
                1. What it does
                2. Key concepts
                3. Potential issues
                """;

            var explanation = await _aiService.GetSimpleResponseAsync(prompt);
            return Ok(new CodeExplanation { Explanation = explanation });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error explaining code");
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}

public record SearchRequest
{
    public string Pattern { get; init; } = string.Empty;
    public string? FilePattern { get; init; }
    public bool CaseSensitive { get; init; }
    public bool UseRegex { get; init; }
    public int? MaxResults { get; init; }
}

public record ContextRequest
{
    public string Query { get; init; } = string.Empty;
    public string? RootPath { get; init; }
    public int? MaxTokens { get; init; }
}

public record ExplainRequest
{
    public string Code { get; init; } = string.Empty;
    public string? Language { get; init; }
}

public record CodeExplanation
{
    public string Explanation { get; init; } = string.Empty;
}
