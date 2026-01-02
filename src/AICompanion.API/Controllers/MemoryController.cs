using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace AICompanion.API.Controllers;

/// <summary>
/// REST API for memory and learning operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MemoryController : ControllerBase
{
    private readonly IMemoryService _memoryService;
    private readonly ILogger<MemoryController> _logger;

    public MemoryController(IMemoryService memoryService, ILogger<MemoryController> logger)
    {
        _memoryService = memoryService;
        _logger = logger;
    }

    /// <summary>
    /// Record a problem.
    /// </summary>
    [HttpPost("problem")]
    public async Task<ActionResult<RecordResponse>> RecordProblem([FromBody] ProblemRequest request)
    {
        try
        {
            var id = await _memoryService.RecordProblemAsync(
                request.Title,
                request.Description,
                request.Context);

            return Ok(new RecordResponse { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording problem");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Record a solution to a problem.
    /// </summary>
    [HttpPost("solution")]
    public async Task<ActionResult<RecordResponse>> RecordSolution([FromBody] SolutionRequest request)
    {
        try
        {
            var id = await _memoryService.RecordSolutionAsync(request.ProblemId, request.Solution);
            return Ok(new RecordResponse { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording solution");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Record an insight.
    /// </summary>
    [HttpPost("insight")]
    public async Task<ActionResult<RecordResponse>> RecordInsight([FromBody] InsightRequest request)
    {
        try
        {
            var id = await _memoryService.RecordInsightAsync(
                request.Title,
                request.Insight,
                request.Tags);

            return Ok(new RecordResponse { Id = id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording insight");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Search memory.
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MemoryEntry>>> Search(
        [FromQuery] string query,
        [FromQuery] int limit = 10)
    {
        try
        {
            var results = await _memoryService.SearchMemoryAsync(query, limit);
            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching memory: {Query}", query);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Get relevant context for a task.
    /// </summary>
    [HttpGet("context")]
    public async Task<ActionResult<IEnumerable<MemoryEntry>>> GetContext(
        [FromQuery] string task,
        [FromQuery] int limit = 5)
    {
        try
        {
            var results = await _memoryService.GetRelevantContextAsync(task, limit);
            return Ok(results);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting context: {Task}", task);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Get daily summary.
    /// </summary>
    [HttpGet("summary/{date}")]
    public async Task<ActionResult<DailySummary>> GetDailySummary(DateOnly date)
    {
        try
        {
            var summary = await _memoryService.GenerateDailySummaryAsync(date);
            return Ok(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting summary for: {Date}", date);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Get recent insights.
    /// </summary>
    [HttpGet("insights")]
    public async Task<ActionResult<IEnumerable<string>>> GetRecentInsights([FromQuery] int days = 7)
    {
        try
        {
            var insights = await _memoryService.GetRecentInsightsAsync(days);
            return Ok(insights);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting recent insights");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Get memory entry by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemoryEntry>> GetById(Guid id)
    {
        try
        {
            var entry = await _memoryService.GetByIdAsync(id);
            if (entry == null)
                return NotFound();

            return Ok(entry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting memory: {Id}", id);
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}

public record ProblemRequest
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Dictionary<string, object>? Context { get; init; }
}

public record SolutionRequest
{
    public Guid ProblemId { get; init; }
    public string Solution { get; init; } = string.Empty;
}

public record InsightRequest
{
    public string Title { get; init; } = string.Empty;
    public string Insight { get; init; } = string.Empty;
    public List<string>? Tags { get; init; }
}

public record RecordResponse
{
    public Guid Id { get; init; }
}
