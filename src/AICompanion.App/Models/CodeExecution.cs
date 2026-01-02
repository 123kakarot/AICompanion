namespace AICompanion.App.Models;

/// <summary>
/// Represents a code execution instance by an AI worker
/// </summary>
public class CodeExecution
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Task identifier
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Worker identifier
    /// </summary>
    public int WorkerId { get; set; }

    /// <summary>
    /// Execution start time
    /// </summary>
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Execution completion time
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Execution status (Analyzing, Generating, Testing, CreatingPR, Completed, Failed)
    /// </summary>
    public string Status { get; set; } = "Analyzing";

    /// <summary>
    /// Git branch name created for this execution
    /// </summary>
    public string? BranchName { get; set; }

    /// <summary>
    /// Pull request URL if created
    /// </summary>
    public string? PullRequestUrl { get; set; }

    /// <summary>
    /// Number of tests that passed
    /// </summary>
    public int? TestsPassed { get; set; }

    /// <summary>
    /// Number of tests that failed
    /// </summary>
    public int? TestsFailed { get; set; }

    /// <summary>
    /// Code coverage percentage (0-100)
    /// </summary>
    public decimal? CodeCoverage { get; set; }

    /// <summary>
    /// Quality score (0-100)
    /// </summary>
    public int? QualityScore { get; set; }

    /// <summary>
    /// Error message if execution failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Summary of changes made
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// Duration in milliseconds
    /// </summary>
    public int? DurationMs { get; set; }

    /// <summary>
    /// Number of retry attempts
    /// </summary>
    public int RetryAttempts { get; set; } = 0;

    // Navigation properties
    public TaskItem Task { get; set; } = null!;
    public AiWorker Worker { get; set; } = null!;
    public ICollection<GeneratedCodeFile> GeneratedFiles { get; set; } = new List<GeneratedCodeFile>();
    public ICollection<TestExecutionResult> TestResults { get; set; } = new List<TestExecutionResult>();
}
