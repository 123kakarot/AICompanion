using AICompanion.Core.Models;

namespace AICompanion.Core.Interfaces;

/// <summary>
/// Service for analyzing and understanding codebases.
/// </summary>
public interface ICodeAnalysisService
{
    /// <summary>
    /// Read file content with metadata.
    /// </summary>
    Task<FileContent> ReadFileAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Find files matching glob pattern.
    /// </summary>
    Task<IEnumerable<string>> GlobFilesAsync(
        string pattern,
        string? basePath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search content across files using regex or literal pattern.
    /// </summary>
    Task<IEnumerable<SearchResult>> SearchContentAsync(
        string pattern,
        SearchOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Parse file and extract code structure.
    /// </summary>
    Task<CodeStructure> ParseFileAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Analyze entire project structure.
    /// </summary>
    Task<ProjectStructure> AnalyzeProjectAsync(
        string rootPath,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Find symbols by name across the project.
    /// </summary>
    Task<IEnumerable<CodeSymbol>> FindSymbolsAsync(
        string query,
        string? rootPath = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Build context from code for AI consumption.
    /// </summary>
    Task<CodeContext> BuildContextAsync(
        string query,
        string? rootPath = null,
        int maxTokens = 4000,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Detect programming language from file extension or content.
    /// </summary>
    string DetectLanguage(string pathOrContent);
}
