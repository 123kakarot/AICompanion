using AICompanion.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace AICompanion.Core.Services;

/// <summary>
/// Service for executing tools and commands safely.
/// </summary>
public class ToolExecutionService : IToolExecutionService
{
    private readonly ILogger<ToolExecutionService> _logger;
    private readonly string _workingDirectory;

    public ToolExecutionService(ILogger<ToolExecutionService> logger)
    {
        _logger = logger;
        _workingDirectory = Directory.GetCurrentDirectory();
    }

    public async Task<CommandResult> ExecuteCommandAsync(
        string command,
        string? workingDirectory = null,
        int timeoutMs = 30000,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        workingDirectory ??= _workingDirectory;

        try
        {
            var isWindows = OperatingSystem.IsWindows();
            var shell = isWindows ? "cmd.exe" : "/bin/bash";
            var args = isWindows ? $"/c {command}" : $"-c \"{command}\"";

            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = shell,
                    Arguments = args,
                    WorkingDirectory = workingDirectory,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            var stdout = new StringBuilder();
            var stderr = new StringBuilder();

            process.OutputDataReceived += (_, e) => { if (e.Data != null) stdout.AppendLine(e.Data); };
            process.ErrorDataReceived += (_, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(timeoutMs);

            try
            {
                await process.WaitForExitAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                throw new TimeoutException($"Command timed out after {timeoutMs}ms");
            }

            stopwatch.Stop();

            return new CommandResult
            {
                ExitCode = process.ExitCode,
                StandardOutput = stdout.ToString(),
                StandardError = stderr.ToString(),
                Duration = stopwatch.Elapsed
            };
        }
        catch (Exception ex) when (ex is not TimeoutException)
        {
            _logger.LogError(ex, "Error executing command: {Command}", command);
            return new CommandResult
            {
                ExitCode = -1,
                StandardError = ex.Message,
                Duration = stopwatch.Elapsed
            };
        }
    }

    public async Task<string> ReadFileAsync(string path, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"File not found: {path}");

        return await File.ReadAllTextAsync(path, cancellationToken);
    }

    public async Task WriteFileAsync(
        string path,
        string content,
        CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(path, content, cancellationToken);
        _logger.LogDebug("Wrote file: {Path}", path);
    }

    public async Task<bool> EditFileAsync(
        string path,
        string oldContent,
        string newContent,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
            return false;

        var content = await File.ReadAllTextAsync(path, cancellationToken);

        if (!content.Contains(oldContent))
            return false;

        var updatedContent = content.Replace(oldContent, newContent);
        await File.WriteAllTextAsync(path, updatedContent, cancellationToken);

        _logger.LogDebug("Edited file: {Path}", path);
        return true;
    }

    public Task<IEnumerable<string>> GlobAsync(
        string pattern,
        string? basePath = null,
        CancellationToken cancellationToken = default)
    {
        basePath ??= _workingDirectory;

        var results = new List<string>();
        var searchPattern = pattern.Replace("/", Path.DirectorySeparatorChar.ToString());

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
                results.AddRange(Directory.EnumerateFiles(dir, file));
            }
        }

        return Task.FromResult<IEnumerable<string>>(results
            .Where(f => !f.Contains("node_modules") && !f.Contains(".git"))
            .OrderBy(f => f)
            .ToList());
    }

    public async Task<IEnumerable<GrepResult>> GrepAsync(
        string pattern,
        string? path = null,
        bool caseInsensitive = false,
        CancellationToken cancellationToken = default)
    {
        path ??= _workingDirectory;
        var results = new List<GrepResult>();

        var regexOptions = caseInsensitive ? RegexOptions.IgnoreCase : RegexOptions.None;
        var regex = new Regex(pattern, regexOptions);

        var files = Directory.Exists(path)
            ? Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .Where(f => !f.Contains("node_modules") && !f.Contains(".git"))
            : File.Exists(path) ? new[] { path } : Array.Empty<string>();

        foreach (var file in files.Take(500))
        {
            if (cancellationToken.IsCancellationRequested) break;

            try
            {
                var lines = await File.ReadAllLinesAsync(file, cancellationToken);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (regex.IsMatch(lines[i]))
                    {
                        results.Add(new GrepResult
                        {
                            FilePath = file,
                            LineNumber = i + 1,
                            LineContent = lines[i]
                        });
                    }
                }
            }
            catch { /* Skip unreadable files */ }
        }

        return results;
    }

    public async Task<WebFetchResult> FetchWebAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Add("User-Agent", "AICompanion/1.0");

            var response = await client.GetAsync(url, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            // Extract title from HTML
            string? title = null;
            var titleMatch = Regex.Match(content, @"<title>([^<]+)</title>", RegexOptions.IgnoreCase);
            if (titleMatch.Success)
            {
                title = titleMatch.Groups[1].Value.Trim();
            }

            return new WebFetchResult
            {
                Success = response.IsSuccessStatusCode,
                Content = content,
                Title = title,
                StatusCode = (int)response.StatusCode
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching URL: {Url}", url);
            return new WebFetchResult
            {
                Success = false,
                Error = ex.Message,
                StatusCode = 0
            };
        }
    }
}
