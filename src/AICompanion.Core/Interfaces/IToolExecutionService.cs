namespace AICompanion.Core.Interfaces;

/// <summary>
/// Service for executing tools/commands on behalf of AI.
/// </summary>
public interface IToolExecutionService
{
    /// <summary>
    /// Execute a shell command.
    /// </summary>
    Task<CommandResult> ExecuteCommandAsync(
        string command,
        string? workingDirectory = null,
        int timeoutMs = 30000,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Read file contents.
    /// </summary>
    Task<string> ReadFileAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Write content to file.
    /// </summary>
    Task WriteFileAsync(
        string path,
        string content,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Edit file with search/replace.
    /// </summary>
    Task<bool> EditFileAsync(
        string path,
        string oldContent,
        string newContent,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search files using glob pattern.
    /// </summary>
    Task<IEnumerable<string>> GlobAsync(
        string pattern,
        string? basePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search file contents using regex.
    /// </summary>
    Task<IEnumerable<GrepResult>> GrepAsync(
        string pattern,
        string? path = null,
        bool caseInsensitive = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetch web content.
    /// </summary>
    Task<WebFetchResult> FetchWebAsync(
        string url,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Result from command execution.
/// </summary>
public class CommandResult
{
    public int ExitCode { get; set; }
    public string StandardOutput { get; set; } = string.Empty;
    public string StandardError { get; set; } = string.Empty;
    public bool Success => ExitCode == 0;
    public TimeSpan Duration { get; set; }
}

/// <summary>
/// Result from grep search.
/// </summary>
public class GrepResult
{
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string LineContent { get; set; } = string.Empty;
}

/// <summary>
/// Result from web fetch.
/// </summary>
public class WebFetchResult
{
    public bool Success { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Title { get; set; }
    public int StatusCode { get; set; }
    public string? Error { get; set; }
}
