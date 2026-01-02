using AICompanion.App.Models;
using AICompanion.App.Models.Enums;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AICompanion.App.Services.TaskExecutor;

/// <summary>
/// Interprets natural language task descriptions using Gemini API with keyword matching fallback.
/// Token-optimized with minimal prompts (~40 tokens).
/// </summary>
public class TaskInterpreter : ITaskInterpreter
{
    private readonly IGeminiService _geminiService;
    private readonly ILogger<TaskInterpreter> _logger;

    public TaskInterpreter(
        IGeminiService geminiService,
        ILogger<TaskInterpreter> logger)
    {
        _geminiService = geminiService;
        _logger = logger;
    }

    public async Task<TaskInterpretation> InterpretAsync(string description, Project? project = null, CancellationToken ct = default)
    {
        try
        {
            // First try keyword matching for instant classification (no API call)
            var keywordResult = TryKeywordMatching(description);
            if (keywordResult != null)
            {
                _logger.LogInformation("Task classified via keywords: {Type}", keywordResult.Type);
                return keywordResult;
            }

            // Fall back to Gemini API for accurate interpretation (with project context)
            return await InterpretWithGeminiAsync(description, project, ct);
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("Rate limit") || ex.Message.Contains("quota"))
        {
            _logger.LogWarning(ex, "Gemini API rate limit hit, using keyword fallback");
            return TryKeywordMatching(description) ?? CreateUnknownInterpretation(description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error interpreting task, using fallback");
            return TryKeywordMatching(description) ?? CreateUnknownInterpretation(description);
        }
    }

    private async Task<TaskInterpretation> InterpretWithGeminiAsync(string description, Project? project, CancellationToken ct)
    {
        // Build prompt with project context if available
        var promptBuilder = new System.Text.StringBuilder();
        promptBuilder.AppendLine("Classify task. Return JSON only:");
        promptBuilder.AppendLine("{\"type\":\"Excel|File|Code|Shell|Research|Analysis\",\"summary\":\"brief\",\"params\":{},\"complexity\":1-10}");
        promptBuilder.AppendLine();

        // Add project context if available
        if (project != null)
        {
            promptBuilder.AppendLine($"Project: {project.Name}");
            if (!string.IsNullOrEmpty(project.Description))
            {
                promptBuilder.AppendLine($"Description: {project.Description}");
            }
            if (!string.IsNullOrEmpty(project.LocalCodePath))
            {
                promptBuilder.AppendLine($"Code Path: {project.LocalCodePath}");
            }
            promptBuilder.AppendLine();
        }

        promptBuilder.AppendLine($"Task: {description}");

        var prompt = promptBuilder.ToString();
        var response = await _geminiService.GetSimpleResponseAsync(prompt);

        try
        {
            // Parse JSON response
            var json = ExtractJsonFromResponse(response);
            var data = JsonSerializer.Deserialize<JsonDocument>(json);

            if (data == null)
            {
                return CreateUnknownInterpretation(description);
            }

            var root = data.RootElement;
            var type = ParseTaskType(root.GetProperty("type").GetString());
            var summary = root.GetProperty("summary").GetString() ?? description;
            var complexity = root.TryGetProperty("complexity", out var complexityProp)
                ? complexityProp.GetInt32()
                : 5;

            var interpretation = new TaskInterpretation
            {
                Type = type,
                Summary = summary,
                EstimatedComplexity = Math.Clamp(complexity, 1, 10),
                Parameters = new Dictionary<string, object>()
            };

            // Extract parameters if present
            if (root.TryGetProperty("params", out var paramsProp))
            {
                foreach (var param in paramsProp.EnumerateObject())
                {
                    interpretation.Parameters[param.Name] = param.Value.ValueKind switch
                    {
                        JsonValueKind.String => param.Value.GetString() ?? string.Empty,
                        JsonValueKind.Number => param.Value.GetInt32(),
                        JsonValueKind.True or JsonValueKind.False => param.Value.GetBoolean(),
                        _ => param.Value.ToString()
                    };
                }
            }

            // Apply type-specific extraction
            EnrichInterpretation(interpretation, description);

            _logger.LogInformation("Task classified via Gemini: {Type}, Complexity: {Complexity}",
                interpretation.Type, interpretation.EstimatedComplexity);

            return interpretation;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse Gemini response, using keyword fallback");
            return TryKeywordMatching(description) ?? CreateUnknownInterpretation(description);
        }
    }

    private TaskInterpretation? TryKeywordMatching(string description)
    {
        var lowerDesc = description.ToLowerInvariant();

        // Excel patterns
        if (Regex.IsMatch(lowerDesc, @"\b(excel|spreadsheet|xlsx|multiplication\s+table|table|grid)\b"))
        {
            var interpretation = new TaskInterpretation
            {
                Type = TaskType.Excel,
                Summary = "Generate Excel spreadsheet",
                EstimatedComplexity = 3,
                Parameters = new Dictionary<string, object>()
            };

            // Extract multiplication table parameters
            var multiplicationMatch = Regex.Match(description, @"multiplication\s+table\s+(\d+)[-\s](\d+)", RegexOptions.IgnoreCase);
            if (multiplicationMatch.Success)
            {
                interpretation.Parameters["range_start"] = int.Parse(multiplicationMatch.Groups[1].Value);
                interpretation.Parameters["range_end"] = int.Parse(multiplicationMatch.Groups[2].Value);
                interpretation.Parameters["operation"] = "multiply";
                interpretation.SuggestedOutputPath = $"multiplication_table_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            }

            return interpretation;
        }

        // File patterns
        if (Regex.IsMatch(lowerDesc, @"\b(create|write|generate)\s+(file|json|config|readme|\.txt|\.json|\.md)\b"))
        {
            var interpretation = new TaskInterpretation
            {
                Type = TaskType.File,
                Summary = "Create file",
                EstimatedComplexity = 2,
                Parameters = new Dictionary<string, object>()
            };

            // Extract filename
            var filenameMatch = Regex.Match(description, @"([\w\-]+\.(json|txt|md|config|xml|yaml|yml))", RegexOptions.IgnoreCase);
            if (filenameMatch.Success)
            {
                interpretation.Parameters["filename"] = filenameMatch.Value;
                interpretation.SuggestedOutputPath = filenameMatch.Value;
            }

            return interpretation;
        }

        // Code patterns
        if (Regex.IsMatch(lowerDesc, @"\b(code|class|function|api|service|controller|component)\b"))
        {
            return new TaskInterpretation
            {
                Type = TaskType.Code,
                Summary = "Generate code",
                EstimatedComplexity = 7,
                Parameters = new Dictionary<string, object>()
            };
        }

        // Shell patterns
        if (Regex.IsMatch(lowerDesc, @"\b(run|execute|list|dir|ls|command|dotnet|npm|git)\b"))
        {
            var interpretation = new TaskInterpretation
            {
                Type = TaskType.Shell,
                Summary = "Execute command",
                EstimatedComplexity = 2,
                Parameters = new Dictionary<string, object>()
            };

            // Extract command if present
            var commandMatch = Regex.Match(description, @"\b(dir|ls|dotnet|npm|git)\s+(.+)", RegexOptions.IgnoreCase);
            if (commandMatch.Success)
            {
                interpretation.Parameters["command"] = commandMatch.Groups[1].Value.ToLower();
                interpretation.Parameters["arguments"] = commandMatch.Groups[2].Value.Trim();
            }

            return interpretation;
        }

        // Analysis patterns
        if (Regex.IsMatch(lowerDesc, @"\b(analyze|review|check|inspect|examine|scan)\b"))
        {
            return new TaskInterpretation
            {
                Type = TaskType.Analysis,
                Summary = "Analyze code/project",
                EstimatedComplexity = 5,
                Parameters = new Dictionary<string, object>()
            };
        }

        // Research patterns
        if (Regex.IsMatch(lowerDesc, @"\b(search|research|find|what is|how to|explain)\b"))
        {
            return new TaskInterpretation
            {
                Type = TaskType.Research,
                Summary = "Research information",
                EstimatedComplexity = 4,
                Parameters = new Dictionary<string, object>()
            };
        }

        return null; // No keyword match
    }

    private void EnrichInterpretation(TaskInterpretation interpretation, string description)
    {
        switch (interpretation.Type)
        {
            case TaskType.Excel:
                // Ensure multiplication table parameters exist
                if (!interpretation.Parameters.ContainsKey("range_start"))
                {
                    var match = Regex.Match(description, @"(\d+)[-\s]*(\d+)", RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        interpretation.Parameters["range_start"] = int.Parse(match.Groups[1].Value);
                        interpretation.Parameters["range_end"] = int.Parse(match.Groups[2].Value);
                    }
                }
                if (string.IsNullOrEmpty(interpretation.SuggestedOutputPath))
                {
                    interpretation.SuggestedOutputPath = $"output_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                }
                break;

            case TaskType.File:
                // Extract filename from description
                if (!interpretation.Parameters.ContainsKey("filename"))
                {
                    var match = Regex.Match(description, @"([\w\-]+\.(json|txt|md|config|xml))", RegexOptions.IgnoreCase);
                    if (match.Success)
                    {
                        interpretation.Parameters["filename"] = match.Value;
                        interpretation.SuggestedOutputPath = match.Value;
                    }
                }
                break;
        }
    }

    private TaskType ParseTaskType(string? typeString)
    {
        return typeString?.ToLowerInvariant() switch
        {
            "excel" or "spreadsheet" => TaskType.Excel,
            "file" or "text" => TaskType.File,
            "code" or "programming" => TaskType.Code,
            "shell" or "command" => TaskType.Shell,
            "research" or "search" => TaskType.Research,
            "analysis" or "analyze" => TaskType.Analysis,
            _ => TaskType.Unknown
        };
    }

    private string ExtractJsonFromResponse(string response)
    {
        // Try to extract JSON from markdown code block
        var match = Regex.Match(response, @"```(?:json)?\s*(\{.+?\})\s*```", RegexOptions.Singleline);
        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        // Try to extract raw JSON
        match = Regex.Match(response, @"(\{.+?\})", RegexOptions.Singleline);
        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        return response;
    }

    private TaskInterpretation CreateUnknownInterpretation(string description)
    {
        return new TaskInterpretation
        {
            Type = TaskType.Unknown,
            Summary = description.Length > 100 ? description.Substring(0, 100) + "..." : description,
            EstimatedComplexity = 5,
            Parameters = new Dictionary<string, object>()
        };
    }
}
