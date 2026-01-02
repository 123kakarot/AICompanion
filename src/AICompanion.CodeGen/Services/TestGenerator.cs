using AICompanion.CodeGen.Interfaces;
using AICompanion.CodeGen.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AICompanion.CodeGen.Services;

/// <summary>
/// Generates comprehensive automated tests for generated code
/// </summary>
public class TestGenerator : ITestGenerator
{
    private readonly ILogger<TestGenerator> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public TestGenerator(
        ILogger<TestGenerator> logger,
        IHttpClientFactory httpClientFactory,
        string apiKey,
        string model = "gemini-2.0-flash")
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.Timeout = TimeSpan.FromMinutes(2);
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<List<GeneratedFile>> GenerateTestsAsync(
        GeneratedCode generatedCode,
        CodeRequirements requirements,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating tests for {Count} files", generatedCode.Files.Count);

        var testFiles = new List<GeneratedFile>();

        // Generate unit tests for each file
        foreach (var file in generatedCode.Files.Where(f => f.FileType != "DTO" && f.FileType != "Entity"))
        {
            var unitTest = await GenerateUnitTestsAsync(file, cancellationToken);
            testFiles.Add(unitTest);
        }

        // Generate integration tests
        var integrationTests = await GenerateIntegrationTestsAsync(generatedCode, requirements, cancellationToken);
        testFiles.AddRange(integrationTests);

        _logger.LogInformation("Generated {Count} test files with {Lines} total lines",
            testFiles.Count, testFiles.Sum(t => t.LineCount));

        return testFiles;
    }

    public async Task<GeneratedFile> GenerateUnitTestsAsync(
        GeneratedFile file,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating unit tests for {FilePath}", file.FilePath);

        var prompt = BuildUnitTestPrompt(file);
        var testCode = await CallGeminiAsync(prompt, cancellationToken);
        var cleanCode = ExtractCode(testCode, file.Language);

        return new GeneratedFile
        {
            FilePath = $"Tests/Unit/{Path.GetFileNameWithoutExtension(file.FilePath)}Tests.cs",
            FileType = "UnitTest",
            Content = cleanCode,
            Language = file.Language,
            LineCount = cleanCode.Split('\n').Length
        };
    }

    public async Task<List<GeneratedFile>> GenerateIntegrationTestsAsync(
        GeneratedCode generatedCode,
        CodeRequirements requirements,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating integration tests for {Type}", requirements.CodeType);

        var prompt = BuildIntegrationTestPrompt(generatedCode, requirements);
        var testCode = await CallGeminiAsync(prompt, cancellationToken);
        var cleanCode = ExtractCode(testCode, requirements.Language);

        return new List<GeneratedFile>
        {
            new GeneratedFile
            {
                FilePath = $"Tests/Integration/{requirements.CodeType}IntegrationTests.cs",
                FileType = "IntegrationTest",
                Content = cleanCode,
                Language = requirements.Language,
                LineCount = cleanCode.Split('\n').Length
            }
        };
    }

    public async Task<List<GeneratedFile>> GenerateTestDataAsync(
        CodeRequirements requirements,
        CancellationToken cancellationToken = default)
    {
        var prompt = $@"Generate test data fixtures for testing {requirements.CodeType}.

Create a test data builder class with:
- Fluent API for building test objects
- Default values
- Methods to customize properties
- Consistent data generation

Language: {requirements.Language}
";

        var code = await CallGeminiAsync(prompt, cancellationToken);
        var cleanCode = ExtractCode(code, requirements.Language);

        return new List<GeneratedFile>
        {
            new GeneratedFile
            {
                FilePath = "Tests/Builders/TestDataBuilder.cs",
                FileType = "TestData",
                Content = cleanCode,
                Language = requirements.Language,
                LineCount = cleanCode.Split('\n').Length
            }
        };
    }

    private string BuildUnitTestPrompt(GeneratedFile file)
    {
        return $@"Generate comprehensive xUnit unit tests for this {file.FileType}.

Code to test:
```{file.Language}
{file.Content}
```

Requirements:
1. Use xUnit testing framework
2. Use Moq for mocking dependencies
3. Follow AAA pattern (Arrange, Act, Assert)
4. Use descriptive test names: Given_When_Then format
5. Test happy path, edge cases, and error conditions
6. Mock all dependencies (ILogger, services, repositories)
7. Use [Fact] for single tests, [Theory] for parameterized tests
8. Include XML comments for test purpose
9. Achieve 80%+ code coverage

Generate complete, compilable test class with:
- Proper namespaces and using statements
- Test fixture setup if needed
- Mock configuration
- 5-10 comprehensive test methods

IMPORTANT: Generate ONLY the test class code, no explanations.";
    }

    private string BuildIntegrationTestPrompt(GeneratedCode generatedCode, CodeRequirements requirements)
    {
        var filesDescription = string.Join("\n", generatedCode.Files.Select(f => $"- {f.FileType}: {f.FilePath}"));

        return $@"Generate integration tests for this {requirements.CodeType} implementation.

Generated Files:
{filesDescription}

Create integration tests that:
1. Use xUnit + WebApplicationFactory (for APIs) or real database
2. Test complete workflows end-to-end
3. Verify all components work together
4. Test database operations (if applicable)
5. Test HTTP endpoints (if API)
6. Include setup/teardown for test isolation
7. Use realistic test data
8. Verify response formats and status codes

Generate 3-5 integration test methods covering:
- Main success scenario
- Error handling
- Data validation
- Authorization (if applicable)

Language: {requirements.Language}
Testing Framework: xUnit

IMPORTANT: Generate complete, compilable integration test class.";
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
                temperature = 0.3, // Lower for consistent test generation
                maxOutputTokens = 8192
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

    private string ExtractCode(string response, string language)
    {
        var codeBlockPattern = $@"```(?:{language}|csharp|cs)?\s*(.*?)\s*```";
        var match = Regex.Match(response, codeBlockPattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);

        return match.Success ? match.Groups[1].Value.Trim() : response.Trim();
    }
}
