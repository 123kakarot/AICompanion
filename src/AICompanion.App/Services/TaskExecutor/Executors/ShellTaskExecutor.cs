using AICompanion.App.Configuration;
using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.IO;

namespace AICompanion.App.Services.TaskExecutor.Executors;

/// <summary>
/// Executes shell commands with security whitelist.
/// Only allows safe, pre-approved commands.
/// </summary>
public class ShellTaskExecutor : ITaskExecutor
{
    private readonly IToolExecutionService _toolService;
    private readonly IOptions<TaskExecutorOptions> _options;
    private readonly ILogger<ShellTaskExecutor> _logger;

    // Security whitelist - only these commands allowed
    private static readonly HashSet<string> AllowedCommands = new(StringComparer.OrdinalIgnoreCase)
    {
        "dir", "ls", "type", "cat", "echo", "dotnet", "npm", "git", "ping", "ipconfig", "hostname"
    };

    public TaskType SupportedType => TaskType.Shell;

    public ShellTaskExecutor(
        IToolExecutionService toolService,
        IOptions<TaskExecutorOptions> options,
        ILogger<ShellTaskExecutor> logger)
    {
        _toolService = toolService;
        _options = options;
        _logger = logger;
    }

    public async Task<TaskExecutionResult> ExecuteAsync(
        TaskInterpretation interpretation,
        IProgressReporter reporter,
        CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            reporter.ReportProgress(0, "🔒 Validating command security...", 10);

            // Extract command
            var command = interpretation.Parameters.GetValueOrDefault("command")?.ToString();
            var arguments = interpretation.Parameters.GetValueOrDefault("arguments")?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(command))
            {
                // Try to parse from summary
                var parts = interpretation.Summary.Split(' ', 2);
                command = parts.Length > 0 ? parts[0] : null;
                arguments = parts.Length > 1 ? parts[1] : string.Empty;
            }

            if (string.IsNullOrEmpty(command))
            {
                return new TaskExecutionResult
                {
                    Success = false,
                    ErrorMessage = "No command specified",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }

            // Security check: whitelist validation
            if (!IsCommandSafe(command))
            {
                _logger.LogWarning("Blocked unsafe command: {Command}", command);
                return new TaskExecutionResult
                {
                    Success = false,
                    ErrorMessage = $"Command '{command}' is not whitelisted for security reasons. Allowed commands: {string.Join(", ", AllowedCommands)}",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }

            reporter.ReportProgress(0, $"⚡ Executing: {command} {arguments}...", 50);

            // Execute command
            var fullCommand = $"{command} {arguments}".Trim();
            var result = await _toolService.ExecuteCommandAsync(fullCommand, timeoutMs: 30000, cancellationToken: ct);

            stopwatch.Stop();

            if (result.Success)
            {
                reporter.ReportCompletion(0, $"✅ Command executed successfully", null);

                _logger.LogInformation("Successfully executed command: {Command}", fullCommand);

                return new TaskExecutionResult
                {
                    Success = true,
                    Summary = $"Executed: {fullCommand}\n\nOutput:\n{result.StandardOutput}",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }
            else
            {
                reporter.ReportProgress(0, $"❌ Command failed with exit code {result.ExitCode}", 100);

                return new TaskExecutionResult
                {
                    Success = false,
                    ErrorMessage = $"Command failed with exit code {result.ExitCode}\n\nError:\n{result.StandardError}",
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing shell command");
            return new TaskExecutionResult
            {
                Success = false,
                ErrorMessage = $"Shell execution failed: {ex.Message}",
                DurationMs = (int)stopwatch.ElapsedMilliseconds
            };
        }
    }

    private bool IsCommandSafe(string command)
    {
        var firstWord = command.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0].ToLower();

        // Remove common path prefixes (e.g., "C:\Windows\System32\cmd.exe" -> "cmd")
        firstWord = Path.GetFileNameWithoutExtension(firstWord);

        return AllowedCommands.Contains(firstWord);
    }
}
