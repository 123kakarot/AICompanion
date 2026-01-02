using AICompanion.CodeGen.Interfaces;
using AICompanion.CodeGen.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AICompanion.CodeGen.Services;

/// <summary>
/// Analyzes task descriptions and extracts code requirements using AI
/// </summary>
public class TaskAnalyzer : ICodeAnalyzer
{
    private readonly ILogger<TaskAnalyzer> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public TaskAnalyzer(
        ILogger<TaskAnalyzer> logger,
        IHttpClientFactory httpClientFactory,
        string apiKey,
        string model = "gemini-2.0-flash")
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<CodeRequirements> AnalyzeTaskAsync(
        string taskDescription,
        int taskId,
        int workerId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Analyzing task {TaskId} for worker {WorkerId}", taskId, workerId);

        var prompt = BuildAnalysisPrompt(taskDescription);

        try
        {
            var analysisText = await CallGeminiAsync(prompt, cancellationToken);
            var requirements = ParseAnalysisResult(analysisText, taskId);

            _logger.LogInformation(
                "Analysis complete. Language: {Language}, Type: {Type}, Complexity: {Complexity}, Files: {FileCount}",
                requirements.Language, requirements.CodeType, requirements.Complexity, requirements.RequiredFiles.Count);

            return requirements;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze task {TaskId}", taskId);
            throw;
        }
    }

    public bool ValidateRequirements(CodeRequirements requirements)
    {
        if (requirements == null)
            return false;

        if (string.IsNullOrWhiteSpace(requirements.Language))
            return false;

        if (string.IsNullOrWhiteSpace(requirements.CodeType))
            return false;

        if (requirements.RequiredFiles.Count == 0)
            return false;

        return true;
    }

    public async Task<CodeRequirements> EnrichWithProjectContextAsync(
        CodeRequirements requirements,
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Enriching requirements with project context from {ProjectPath}", projectPath);

        // Detect existing patterns in project
        var patterns = await DetectProjectPatternsAsync(projectPath, cancellationToken);

        // Add patterns to context
        requirements.Context["ProjectPath"] = projectPath;
        requirements.Context["ArchitecturePattern"] = patterns.ArchitecturePattern;
        requirements.Context["NamingConvention"] = patterns.NamingConvention;
        requirements.Context["TestingFramework"] = patterns.TestingFramework;

        return requirements;
    }

    private string BuildAnalysisPrompt(string taskDescription)
    {
        return $@"You are a senior software architect analyzing a coding task.

Task Description: {taskDescription}

Analyze this task and provide a detailed breakdown in the following JSON format:

{{
    ""language"": ""primary programming language (C#, TypeScript, etc.)"",
    ""codeType"": ""type of code (API, Component, Service, Database, etc.)"",
    ""requiredFiles"": [
        ""list of files that need to be created (e.g., Controllers/UserController.cs)""
    ],
    ""techStack"": [
        ""technologies required (e.g., ASP.NET Core, Entity Framework, React)""
    ],
    ""complexity"": ""Simple, Medium, or Complex"",
    ""estimatedMinutes"": estimated time in minutes as number,
    ""dependencies"": [
        ""required NuGet packages or npm packages""
    ],
    ""context"": {{
        ""description"": ""brief description of what needs to be implemented"",
        ""approach"": ""recommended implementation approach"",
        ""considerations"": ""important things to consider""
    }}
}}

Provide ONLY the JSON response, no additional text.";
    }

    private async Task<string> CallGeminiAsync(string prompt, CancellationToken cancellationToken)
    {
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.3, // Lower temperature for more consistent analysis
                maxOutputTokens = 4096
            }
        };

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";
        var jsonContent = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        var jsonDoc = JsonDocument.Parse(responseText);

        var text = jsonDoc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return text ?? throw new InvalidOperationException("Empty response from Gemini API");
    }

    private CodeRequirements ParseAnalysisResult(string analysisText, int taskId)
    {
        // Extract JSON from response (may have markdown code blocks)
        var jsonMatch = Regex.Match(analysisText, @"```json\s*(.*?)\s*```", RegexOptions.Singleline);
        var jsonText = jsonMatch.Success ? jsonMatch.Groups[1].Value : analysisText.Trim();

        // Remove any remaining markdown
        jsonText = jsonText.Replace("```", "").Trim();

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var parsed = JsonSerializer.Deserialize<JsonElement>(jsonText, options);

            var requirements = new CodeRequirements
            {
                TaskId = taskId,
                Language = parsed.GetProperty("language").GetString() ?? "C#",
                CodeType = parsed.GetProperty("codeType").GetString() ?? "Unknown",
                Complexity = parsed.GetProperty("complexity").GetString() ?? "Medium",
                EstimatedMinutes = parsed.GetProperty("estimatedMinutes").GetInt32()
            };

            // Parse arrays
            if (parsed.TryGetProperty("requiredFiles", out var files))
            {
                foreach (var file in files.EnumerateArray())
                {
                    requirements.RequiredFiles.Add(file.GetString() ?? "");
                }
            }

            if (parsed.TryGetProperty("techStack", out var tech))
            {
                foreach (var item in tech.EnumerateArray())
                {
                    requirements.TechStack.Add(item.GetString() ?? "");
                }
            }

            if (parsed.TryGetProperty("dependencies", out var deps))
            {
                foreach (var dep in deps.EnumerateArray())
                {
                    requirements.Dependencies.Add(dep.GetString() ?? "");
                }
            }

            // Parse context
            if (parsed.TryGetProperty("context", out var context))
            {
                foreach (var prop in context.EnumerateObject())
                {
                    requirements.Context[prop.Name] = prop.Value.GetString() ?? "";
                }
            }

            return requirements;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse analysis result: {Text}", jsonText);
            throw new InvalidOperationException("Failed to parse AI analysis result", ex);
        }
    }

    private async Task<ProjectPatterns> DetectProjectPatternsAsync(
        string projectPath,
        CancellationToken cancellationToken)
    {
        // Simple pattern detection - can be enhanced later
        var patterns = new ProjectPatterns
        {
            ArchitecturePattern = "Repository Pattern",
            NamingConvention = "PascalCase",
            TestingFramework = "xUnit"
        };

        // Check for common patterns in project files
        if (Directory.Exists(projectPath))
        {
            var hasControllers = Directory.GetFiles(projectPath, "*Controller.cs", SearchOption.AllDirectories).Any();
            var hasRepositories = Directory.GetFiles(projectPath, "*Repository.cs", SearchOption.AllDirectories).Any();

            if (hasControllers && hasRepositories)
            {
                patterns.ArchitecturePattern = "MVC with Repository Pattern";
            }
        }

        return await Task.FromResult(patterns);
    }

    private class ProjectPatterns
    {
        public string ArchitecturePattern { get; set; } = "";
        public string NamingConvention { get; set; } = "";
        public string TestingFramework { get; set; } = "";
    }
}
