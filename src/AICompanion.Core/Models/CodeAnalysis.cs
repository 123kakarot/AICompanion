namespace AICompanion.Core.Models;

/// <summary>
/// Represents file content with metadata.
/// </summary>
public class FileContent
{
    public string Path { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public long Size { get; set; }
    public DateTime LastModified { get; set; }
    public int LineCount { get; set; }
    public string? Encoding { get; set; }
}

/// <summary>
/// Result from searching file contents.
/// </summary>
public class SearchResult
{
    public string FilePath { get; set; } = string.Empty;
    public int LineNumber { get; set; }
    public string LineContent { get; set; } = string.Empty;
    public string? MatchedText { get; set; }
    public int ContextStart { get; set; }
    public int ContextEnd { get; set; }
}

/// <summary>
/// Options for content search operations.
/// </summary>
public class SearchOptions
{
    public string? FilePattern { get; set; }
    public bool CaseSensitive { get; set; }
    public bool UseRegex { get; set; }
    public int MaxResults { get; set; } = 100;
    public int ContextLines { get; set; } = 2;
    public List<string> ExcludePatterns { get; set; } = ["node_modules", "bin", "obj", ".git"];
}

/// <summary>
/// Represents parsed code structure.
/// </summary>
public class CodeStructure
{
    public string FilePath { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public List<CodeSymbol> Symbols { get; set; } = [];
    public List<string> Imports { get; set; } = [];
    public List<string> Exports { get; set; } = [];
}

/// <summary>
/// Represents a code symbol (class, function, variable).
/// </summary>
public class CodeSymbol
{
    public string Name { get; set; } = string.Empty;
    public SymbolKind Kind { get; set; }
    public string? Type { get; set; }
    public int StartLine { get; set; }
    public int EndLine { get; set; }
    public string? Documentation { get; set; }
    public List<CodeSymbol> Children { get; set; } = [];
}

/// <summary>
/// Types of code symbols.
/// </summary>
public enum SymbolKind
{
    Namespace,
    Class,
    Interface,
    Struct,
    Enum,
    Method,
    Property,
    Field,
    Constructor,
    Function,
    Variable,
    Constant,
    Parameter
}

/// <summary>
/// Represents project structure analysis.
/// </summary>
public class ProjectStructure
{
    public string RootPath { get; set; } = string.Empty;
    public string ProjectType { get; set; } = string.Empty;
    public List<string> Languages { get; set; } = [];
    public List<ProjectFile> Files { get; set; } = [];
    public Dictionary<string, int> FileCountByType { get; set; } = [];
    public long TotalSize { get; set; }
    public int TotalLines { get; set; }
}

/// <summary>
/// Represents a file in project structure.
/// </summary>
public class ProjectFile
{
    public string Path { get; set; } = string.Empty;
    public string RelativePath { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public long Size { get; set; }
    public int LineCount { get; set; }
}

/// <summary>
/// Context built from code for AI consumption.
/// </summary>
public class CodeContext
{
    public string Query { get; set; } = string.Empty;
    public List<FileContent> RelevantFiles { get; set; } = [];
    public List<CodeSymbol> RelevantSymbols { get; set; } = [];
    public int TotalTokens { get; set; }
    public string FormattedContext { get; set; } = string.Empty;
}
