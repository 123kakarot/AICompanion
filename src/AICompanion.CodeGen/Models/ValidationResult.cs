namespace AICompanion.CodeGen.Models;

/// <summary>
/// Represents the result of code validation
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// Whether validation passed
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Whether code compiles successfully
    /// </summary>
    public bool CompilationSucceeded { get; set; }

    /// <summary>
    /// Number of tests passed
    /// </summary>
    public int TestsPassed { get; set; }

    /// <summary>
    /// Number of tests failed
    /// </summary>
    public int TestsFailed { get; set; }

    /// <summary>
    /// Code coverage percentage
    /// </summary>
    public decimal CodeCoverage { get; set; }

    /// <summary>
    /// Quality score (0-100)
    /// </summary>
    public int QualityScore { get; set; }

    /// <summary>
    /// Security vulnerabilities found
    /// </summary>
    public List<SecurityIssue> SecurityIssues { get; set; } = new();

    /// <summary>
    /// Code quality issues
    /// </summary>
    public List<QualityIssue> QualityIssues { get; set; } = new();

    /// <summary>
    /// Compilation errors
    /// </summary>
    public List<string> CompilationErrors { get; set; } = new();

    /// <summary>
    /// Test failures
    /// </summary>
    public List<TestFailure> TestFailures { get; set; } = new();

    /// <summary>
    /// Validation timestamp
    /// </summary>
    public DateTime ValidatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Security issue found in code
/// </summary>
public class SecurityIssue
{
    public string Severity { get; set; } = string.Empty; // Critical, High, Medium, Low
    public string Category { get; set; } = string.Empty; // SQL Injection, XSS, etc.
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
}

/// <summary>
/// Code quality issue
/// </summary>
public class QualityIssue
{
    public string Severity { get; set; } = string.Empty; // Error, Warning, Info
    public string Category { get; set; } = string.Empty; // Naming, Structure, Performance
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Suggestion { get; set; } = string.Empty;
}

/// <summary>
/// Test failure information
/// </summary>
public class TestFailure
{
    public string TestName { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string StackTrace { get; set; } = string.Empty;
    public int DurationMs { get; set; }
}
