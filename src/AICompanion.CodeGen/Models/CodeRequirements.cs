namespace AICompanion.CodeGen.Models;

/// <summary>
/// Represents analyzed code requirements from a task description
/// </summary>
public class CodeRequirements
{
    /// <summary>
    /// Task identifier
    /// </summary>
    public int TaskId { get; set; }

    /// <summary>
    /// Primary programming language (C#, TypeScript, etc.)
    /// </summary>
    public string Language { get; set; } = string.Empty;

    /// <summary>
    /// Type of code to generate (API, Component, Service, etc.)
    /// </summary>
    public string CodeType { get; set; } = string.Empty;

    /// <summary>
    /// List of files that need to be created
    /// </summary>
    public List<string> RequiredFiles { get; set; } = new();

    /// <summary>
    /// Technology stack requirements
    /// </summary>
    public List<string> TechStack { get; set; } = new();

    /// <summary>
    /// Complexity level (Simple, Medium, Complex)
    /// </summary>
    public string Complexity { get; set; } = "Medium";

    /// <summary>
    /// Estimated time in minutes
    /// </summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>
    /// Additional context or constraints
    /// </summary>
    public Dictionary<string, string> Context { get; set; } = new();

    /// <summary>
    /// Dependencies required for implementation
    /// </summary>
    public List<string> Dependencies { get; set; } = new();
}
