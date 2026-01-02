namespace AICompanion.App.Models;

/// <summary>
/// Represents a test execution result
/// </summary>
public class TestExecutionResult
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Code execution identifier
    /// </summary>
    public int CodeExecutionId { get; set; }

    /// <summary>
    /// Test name
    /// </summary>
    public string TestName { get; set; } = string.Empty;

    /// <summary>
    /// Test type (Unit, Integration, E2E)
    /// </summary>
    public string TestType { get; set; } = "Unit";

    /// <summary>
    /// Whether the test passed
    /// </summary>
    public bool Passed { get; set; }

    /// <summary>
    /// Error message if test failed
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Stack trace if test failed
    /// </summary>
    public string? StackTrace { get; set; }

    /// <summary>
    /// Test execution duration in milliseconds
    /// </summary>
    public int DurationMs { get; set; }

    /// <summary>
    /// Test execution timestamp
    /// </summary>
    public DateTime RunAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Test file path
    /// </summary>
    public string? TestFilePath { get; set; }

    // Navigation properties
    public CodeExecution CodeExecution { get; set; } = null!;
}
