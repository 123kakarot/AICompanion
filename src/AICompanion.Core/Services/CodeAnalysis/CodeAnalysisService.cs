using AICompanion.Core.Interfaces;
using AICompanion.Core.Models;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.RegularExpressions;

namespace AICompanion.Core.Services.CodeAnalysis;

/// <summary>
/// Service for reading, searching, and analyzing code files.
/// </summary>
public class CodeAnalysisService : ICodeAnalysisService
{
    private readonly ILogger<CodeAnalysisService> _logger;
    private readonly IAIService _aiService;

    private static readonly Dictionary<string, string> ExtensionToLanguage = new(StringComparer.OrdinalIgnoreCase)
    {
        [".cs"] = "csharp", [".csx"] = "csharp",
        [".ts"] = "typescript", [".tsx"] = "typescript",
        [".js"] = "javascript", [".jsx"] = "javascript", [".mjs"] = "javascript",
        [".py"] = "python", [".pyw"] = "python",
        [".java"] = "java",
        [".go"] = "go",
        [".rs"] = "rust",
        [".cpp"] = "cpp", [".cc"] = "cpp", [".cxx"] = "cpp", [".c"] = "c", [".h"] = "c",
        [".rb"] = "ruby",
        [".php"] = "php",
        [".swift"] = "swift",
        [".kt"] = "kotlin", [".kts"] = "kotlin",
        [".sql"] = "sql",
        [".html"] = "html", [".htm"] = "html",
        [".css"] = "css", [".scss"] = "scss", [".sass"] = "sass", [".less"] = "less",
        [".json"] = "json",
        [".xml"] = "xml", [".xaml"] = "xml", [".csproj"] = "xml",
        [".yaml"] = "yaml", [".yml"] = "yaml",
        [".md"] = "markdown",
        [".sh"] = "bash", [".bash"] = "bash",
        [".ps1"] = "powershell",
    };

    public CodeAnalysisService(ILogger<CodeAnalysisService> logger, IAIService aiService)
    {
        _logger = logger;
        _aiService = aiService;
    }

    public async Task<FileContent> ReadFileAsync(string path, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"File not found: {path}");

        var info = new FileInfo(path);
        var content = await File.ReadAllTextAsync(path, cancellationToken);

        return new FileContent
        {
            Path = path,
            Content = content,
            Language = DetectLanguage(path),
            Size = info.Length,
            LastModified = info.LastWriteTimeUtc,
            LineCount = content.Split('\n').Length,
            Encoding = "utf-8"
        };
    }

    public Task<IEnumerable<string>> GlobFilesAsync(
        string pattern,
        string? basePath = null,
        CancellationToken cancellationToken = default)
    {
        basePath ??= Directory.GetCurrentDirectory();

        var results = new List<string>();
        var searchPattern = pattern.Replace("/", Path.DirectorySeparatorChar.ToString());

        // Handle ** recursive pattern
        if (searchPattern.Contains("**"))
        {
            var parts = searchPattern.Split(new[] { "**" }, 2, StringSplitOptions.None);
            var basePattern = parts[0].TrimEnd(Path.DirectorySeparatorChar);
            var filePattern = parts.Length > 1 ? parts[1].TrimStart(Path.DirectorySeparatorChar) : "*";

            var searchBase = string.IsNullOrEmpty(basePattern) ? basePath : Path.Combine(basePath, basePattern);

            if (Directory.Exists(searchBase))
            {
                results.AddRange(Directory.EnumerateFiles(
                    searchBase,
                    string.IsNullOrEmpty(filePattern) ? "*" : filePattern,
                    SearchOption.AllDirectories));
            }
        }
        else
        {
            var fullPath = Path.Combine(basePath, searchPattern);
            var dir = Path.GetDirectoryName(fullPath) ?? basePath;
            var file = Path.GetFileName(fullPath);

            if (Directory.Exists(dir))
            {
                results.AddRange(Directory.EnumerateFiles(dir, file, SearchOption.TopDirectoryOnly));
            }
        }

        // Filter out common exclusions
        var filtered = results
            .Where(f => !f.Contains("node_modules") &&
                       !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
                       !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") &&
                       !f.Contains($"{Path.DirectorySeparatorChar}.git{Path.DirectorySeparatorChar}"))
            .OrderBy(f => f);

        return Task.FromResult<IEnumerable<string>>(filtered.ToList());
    }

    public async Task<IEnumerable<SearchResult>> SearchContentAsync(
        string pattern,
        SearchOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new SearchOptions();
        var results = new List<SearchResult>();

        var basePath = Directory.GetCurrentDirectory();
        var files = await GlobFilesAsync(options.FilePattern ?? "**/*", basePath, cancellationToken);

        var regex = new Regex(
            options.UseRegex ? pattern : Regex.Escape(pattern),
            options.CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase);

        foreach (var file in files)
        {
            if (cancellationToken.IsCancellationRequested) break;
            if (results.Count >= options.MaxResults) break;

            try
            {
                var lines = await File.ReadAllLinesAsync(file, cancellationToken);
                for (int i = 0; i < lines.Length; i++)
                {
                    var match = regex.Match(lines[i]);
                    if (match.Success)
                    {
                        results.Add(new SearchResult
                        {
                            FilePath = file,
                            LineNumber = i + 1,
                            LineContent = lines[i],
                            MatchedText = match.Value,
                            ContextStart = Math.Max(0, i - options.ContextLines),
                            ContextEnd = Math.Min(lines.Length - 1, i + options.ContextLines)
                        });

                        if (results.Count >= options.MaxResults) break;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Error reading file {Path}", file);
            }
        }

        return results;
    }

    public async Task<CodeStructure> ParseFileAsync(string path, CancellationToken cancellationToken = default)
    {
        var content = await ReadFileAsync(path, cancellationToken);
        var language = content.Language;
        var symbols = new List<CodeSymbol>();

        // Basic parsing using regex patterns for common structures
        symbols.AddRange(ParseSymbols(content.Content, language));

        return new CodeStructure
        {
            FilePath = path,
            Language = language,
            Symbols = symbols,
            Imports = ExtractImports(content.Content, language),
            Exports = ExtractExports(content.Content, language)
        };
    }

    public async Task<ProjectStructure> AnalyzeProjectAsync(
        string rootPath,
        CancellationToken cancellationToken = default)
    {
        var files = new List<ProjectFile>();
        var fileCountByType = new Dictionary<string, int>();
        long totalSize = 0;
        int totalLines = 0;
        var languages = new HashSet<string>();

        var allFiles = await GlobFilesAsync("**/*", rootPath, cancellationToken);

        foreach (var filePath in allFiles)
        {
            if (cancellationToken.IsCancellationRequested) break;

            try
            {
                var info = new FileInfo(filePath);
                var language = DetectLanguage(filePath);
                var lineCount = File.ReadLines(filePath).Count();

                files.Add(new ProjectFile
                {
                    Path = filePath,
                    RelativePath = Path.GetRelativePath(rootPath, filePath),
                    Language = language,
                    Size = info.Length,
                    LineCount = lineCount
                });

                totalSize += info.Length;
                totalLines += lineCount;
                languages.Add(language);

                var ext = info.Extension.ToLowerInvariant();
                fileCountByType[ext] = fileCountByType.GetValueOrDefault(ext, 0) + 1;
            }
            catch { /* Skip unreadable files */ }
        }

        return new ProjectStructure
        {
            RootPath = rootPath,
            ProjectType = DetectProjectType(rootPath),
            Languages = languages.Where(l => l != "unknown").ToList(),
            Files = files,
            FileCountByType = fileCountByType,
            TotalSize = totalSize,
            TotalLines = totalLines
        };
    }

    public async Task<IEnumerable<CodeSymbol>> FindSymbolsAsync(
        string query,
        string? rootPath = null,
        CancellationToken cancellationToken = default)
    {
        rootPath ??= Directory.GetCurrentDirectory();
        var symbols = new List<CodeSymbol>();

        var codeFiles = await GlobFilesAsync("**/*.{cs,ts,js,py,java,go}", rootPath, cancellationToken);

        foreach (var file in codeFiles.Take(100)) // Limit for performance
        {
            if (cancellationToken.IsCancellationRequested) break;

            try
            {
                var structure = await ParseFileAsync(file, cancellationToken);
                symbols.AddRange(structure.Symbols.Where(s =>
                    s.Name.Contains(query, StringComparison.OrdinalIgnoreCase)));
            }
            catch { /* Skip parse errors */ }
        }

        return symbols;
    }

    public async Task<CodeContext> BuildContextAsync(
        string query,
        string? rootPath = null,
        int maxTokens = 4000,
        CancellationToken cancellationToken = default)
    {
        rootPath ??= Directory.GetCurrentDirectory();

        // Search for relevant files
        var searchResults = await SearchContentAsync(query, new SearchOptions
        {
            MaxResults = 20,
            ContextLines = 3
        }, cancellationToken);

        var relevantFiles = new List<FileContent>();
        var relevantSymbols = new List<CodeSymbol>();
        var contextBuilder = new StringBuilder();
        int currentTokens = 0;

        // Add relevant file snippets
        foreach (var result in searchResults)
        {
            if (currentTokens >= maxTokens) break;

            try
            {
                var content = await ReadFileAsync(result.FilePath, cancellationToken);
                var snippet = ExtractSnippet(content.Content, result.LineNumber, 10);
                var tokens = _aiService.EstimateTokenCount(snippet);

                if (currentTokens + tokens <= maxTokens)
                {
                    contextBuilder.AppendLine($"### {Path.GetFileName(result.FilePath)}:{result.LineNumber}");
                    contextBuilder.AppendLine($"```{content.Language}");
                    contextBuilder.AppendLine(snippet);
                    contextBuilder.AppendLine("```");
                    contextBuilder.AppendLine();

                    currentTokens += tokens;
                    relevantFiles.Add(content);
                }
            }
            catch { /* Skip errors */ }
        }

        return new CodeContext
        {
            Query = query,
            RelevantFiles = relevantFiles,
            RelevantSymbols = relevantSymbols,
            TotalTokens = currentTokens,
            FormattedContext = contextBuilder.ToString()
        };
    }

    public string DetectLanguage(string pathOrContent)
    {
        var ext = Path.GetExtension(pathOrContent);
        return ExtensionToLanguage.GetValueOrDefault(ext, "unknown");
    }

    private List<CodeSymbol> ParseSymbols(string content, string language)
    {
        var symbols = new List<CodeSymbol>();
        var lines = content.Split('\n');

        // C# patterns
        if (language == "csharp")
        {
            var classRegex = new Regex(@"^\s*(public|private|internal|protected)?\s*(static)?\s*(class|interface|struct|enum|record)\s+(\w+)", RegexOptions.Multiline);
            var methodRegex = new Regex(@"^\s*(public|private|internal|protected)?\s*(static|async|virtual|override)?\s*\w+\s+(\w+)\s*\(", RegexOptions.Multiline);

            foreach (Match match in classRegex.Matches(content))
            {
                var lineNumber = content[..match.Index].Split('\n').Length;
                symbols.Add(new CodeSymbol
                {
                    Name = match.Groups[4].Value,
                    Kind = match.Groups[3].Value switch
                    {
                        "class" or "record" => SymbolKind.Class,
                        "interface" => SymbolKind.Interface,
                        "struct" => SymbolKind.Struct,
                        "enum" => SymbolKind.Enum,
                        _ => SymbolKind.Class
                    },
                    StartLine = lineNumber
                });
            }
        }

        return symbols;
    }

    private List<string> ExtractImports(string content, string language)
    {
        var imports = new List<string>();
        var regex = language switch
        {
            "csharp" => new Regex(@"^using\s+[\w.]+;", RegexOptions.Multiline),
            "typescript" or "javascript" => new Regex(@"^import\s+.+from\s+['""].+['""]", RegexOptions.Multiline),
            "python" => new Regex(@"^(?:from\s+\S+\s+)?import\s+.+", RegexOptions.Multiline),
            _ => null
        };

        if (regex != null)
        {
            foreach (Match match in regex.Matches(content))
            {
                imports.Add(match.Value.Trim());
            }
        }

        return imports;
    }

    private List<string> ExtractExports(string content, string language)
    {
        var exports = new List<string>();
        if (language == "typescript" || language == "javascript")
        {
            var regex = new Regex(@"^export\s+(default\s+)?(?:class|function|const|let|var|interface|type)\s+(\w+)", RegexOptions.Multiline);
            foreach (Match match in regex.Matches(content))
            {
                exports.Add(match.Groups[2].Value);
            }
        }
        return exports;
    }

    private string DetectProjectType(string rootPath)
    {
        if (File.Exists(Path.Combine(rootPath, "package.json"))) return "node";
        if (Directory.GetFiles(rootPath, "*.sln").Any()) return "dotnet";
        if (Directory.GetFiles(rootPath, "*.csproj").Any()) return "dotnet";
        if (File.Exists(Path.Combine(rootPath, "Cargo.toml"))) return "rust";
        if (File.Exists(Path.Combine(rootPath, "go.mod"))) return "go";
        if (File.Exists(Path.Combine(rootPath, "requirements.txt"))) return "python";
        if (File.Exists(Path.Combine(rootPath, "pom.xml"))) return "java";
        return "unknown";
    }

    private string ExtractSnippet(string content, int centerLine, int contextLines)
    {
        var lines = content.Split('\n');
        var start = Math.Max(0, centerLine - contextLines - 1);
        var end = Math.Min(lines.Length, centerLine + contextLines);
        return string.Join('\n', lines.Skip(start).Take(end - start));
    }
}
