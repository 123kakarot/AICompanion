using AICompanion.CodeGen.Interfaces;
using AICompanion.CodeGen.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AICompanion.CodeGen.Services;

/// <summary>
/// Generates production-ready code using Gemini AI with specialized prompts
/// </summary>
public class GeminiCodeGenerator : ICodeGenerator
{
    private readonly ILogger<GeminiCodeGenerator> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiCodeGenerator(
        ILogger<GeminiCodeGenerator> logger,
        IHttpClientFactory httpClientFactory,
        string apiKey,
        string model = "gemini-2.0-flash")
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.Timeout = TimeSpan.FromMinutes(2); // Longer timeout for code generation
        _apiKey = apiKey;
        _model = model;
    }

    public async Task<GeneratedCode> GenerateCodeAsync(
        CodeRequirements requirements,
        Dictionary<string, object>? workerContext = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Generating code for task {TaskId}. Language: {Language}, Type: {Type}, Files: {Count}",
            requirements.TaskId, requirements.Language, requirements.CodeType, requirements.RequiredFiles.Count);

        var generatedCode = new GeneratedCode
        {
            TaskId = requirements.TaskId,
            WorkerId = workerContext?.ContainsKey("WorkerId") == true
                ? Convert.ToInt32(workerContext["WorkerId"])
                : 0
        };

        try
        {
            // Generate each required file
            foreach (var fileType in GetFileTypesToGenerate(requirements))
            {
                _logger.LogInformation("Generating {FileType} for task {TaskId}", fileType, requirements.TaskId);

                var file = await GenerateFileAsync(fileType, requirements, cancellationToken);
                generatedCode.Files.Add(file);
            }

            // Generate summary
            generatedCode.Summary = $"Generated {generatedCode.Files.Count} files for {requirements.CodeType} implementation";

            _logger.LogInformation(
                "Code generation complete. Generated {Count} files, {Lines} total lines",
                generatedCode.Files.Count,
                generatedCode.Files.Sum(f => f.LineCount));

            return generatedCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate code for task {TaskId}", requirements.TaskId);
            throw;
        }
    }

    public async Task<GeneratedFile> GenerateFileAsync(
        string fileType,
        CodeRequirements requirements,
        CancellationToken cancellationToken = default)
    {
        var prompt = BuildCodePrompt(fileType, requirements);
        var code = await CallGeminiForCodeAsync(prompt, cancellationToken);

        // Extract code from markdown if present
        var cleanCode = ExtractCodeFromResponse(code, requirements.Language);

        var file = new GeneratedFile
        {
            FileType = fileType,
            Content = cleanCode,
            Language = requirements.Language,
            LineCount = cleanCode.Split('\n').Length,
            FilePath = DetermineFilePath(fileType, requirements)
        };

        return file;
    }

    public async Task<GeneratedCode> FixCompilationErrorsAsync(
        GeneratedCode generatedCode,
        List<string> errors,
        CancellationToken cancellationToken = default)
    {
        _logger.LogWarning("Attempting to fix {Count} compilation errors", errors.Count);

        var prompt = BuildFixPrompt(generatedCode, errors);
        var fixedCodeText = await CallGeminiForCodeAsync(prompt, cancellationToken);

        // Parse fixed code and update files
        var fixedCode = ParseFixedCode(fixedCodeText, generatedCode);
        fixedCode.GenerationId = Guid.NewGuid().ToString();

        return fixedCode;
    }

    private List<string> GetFileTypesToGenerate(CodeRequirements requirements)
    {
        var fileTypes = new List<string>();

        if (requirements.CodeType.Contains("API", StringComparison.OrdinalIgnoreCase))
        {
            fileTypes.AddRange(new[] { "Controller", "Service", "ServiceInterface", "DTO", "Validator" });
        }
        else if (requirements.CodeType.Contains("Component", StringComparison.OrdinalIgnoreCase))
        {
            fileTypes.AddRange(new[] { "Component", "Props", "Styles" });
        }
        else if (requirements.CodeType.Contains("Service", StringComparison.OrdinalIgnoreCase))
        {
            fileTypes.AddRange(new[] { "Service", "ServiceInterface", "Models" });
        }
        else if (requirements.CodeType.Contains("Database", StringComparison.OrdinalIgnoreCase))
        {
            fileTypes.AddRange(new[] { "Entity", "Configuration", "Migration" });
        }
        else
        {
            // Fallback: generate based on required files
            fileTypes.Add("Implementation");
        }

        return fileTypes;
    }

    private string BuildCodePrompt(string fileType, CodeRequirements requirements)
    {
        var projectContext = requirements.Context.TryGetValue("ArchitecturePattern", out var pattern)
            ? pattern
            : "Clean Architecture";

        var basePrompt = $@"You are an expert {requirements.Language} developer generating production-ready code.

Task: {requirements.Context.GetValueOrDefault("description", "Generate code")}
File Type: {fileType}
Language: {requirements.Language}
Architecture: {projectContext}
Tech Stack: {string.Join(", ", requirements.TechStack)}

Requirements:
{string.Join("\n", requirements.RequiredFiles.Select(f => $"- {f}"))}

Generate ONLY the {fileType} code with:
1. Proper namespace and using statements
2. XML documentation comments
3. Error handling with try-catch
4. Async/await for I/O operations
5. Dependency injection
6. SOLID principles
7. Clean, readable code with meaningful names
8. Input validation
9. Logging statements

";

        // Add file-type specific instructions
        return fileType switch
        {
            "Controller" => basePrompt + GetControllerInstructions(requirements),
            "Service" => basePrompt + GetServiceInstructions(requirements),
            "Component" => basePrompt + GetComponentInstructions(requirements),
            "Entity" => basePrompt + GetEntityInstructions(requirements),
            _ => basePrompt + "Generate the implementation following best practices."
        };
    }

    private string GetControllerInstructions(CodeRequirements requirements)
    {
        return @"
Controller-specific requirements:
- Inherit from ControllerBase
- Use [ApiController] and [Route] attributes
- Return ActionResult<T> with proper HTTP status codes
- Include [HttpGet], [HttpPost], [HttpPut], [HttpDelete] attributes
- Validate inputs with [FromBody], [FromRoute], [FromQuery]
- Use ProblemDetails for errors
- Add [ProducesResponseType] attributes
- Include Swagger/OpenAPI comments

Example structure:
```csharp
[ApiController]
[Route(""api/[controller]"")]
public class YourController : ControllerBase
{
    private readonly IYourService _service;
    private readonly ILogger<YourController> _logger;

    public YourController(IYourService service, ILogger<YourController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<YourDto>>> GetAll()
    {
        try
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ""Failed to get all items"");
            return StatusCode(500, new ProblemDetails { Title = ""Internal Server Error"" });
        }
    }
}
```
";
    }

    private string GetServiceInstructions(CodeRequirements requirements)
    {
        return @"
Service-specific requirements:
- Create interface and implementation
- Use async/await for all I/O operations
- Inject dependencies via constructor
- Add comprehensive error handling
- Include detailed logging
- Use repository pattern for data access
- Return DTOs, not entities
- Validate business rules

Example structure:
```csharp
public interface IYourService
{
    Task<IEnumerable<YourDto>> GetAllAsync();
    Task<YourDto?> GetByIdAsync(int id);
    Task<YourDto> CreateAsync(YourDto dto);
}

public class YourService : IYourService
{
    private readonly IRepository<YourEntity> _repository;
    private readonly ILogger<YourService> _logger;

    public YourService(IRepository<YourEntity> repository, ILogger<YourService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<YourDto>> GetAllAsync()
    {
        _logger.LogInformation(""Fetching all items"");
        var entities = await _repository.GetAllAsync();
        return entities.Select(MapToDto);
    }
}
```
";
    }

    private string GetComponentInstructions(CodeRequirements requirements)
    {
        return @"
React Component requirements:
- Use functional components with hooks
- Add TypeScript interfaces for props
- Include proper prop validation
- Use meaningful variable names
- Add JSDoc comments
- Implement error boundaries
- Use proper accessibility attributes
- Optimize with useMemo/useCallback where needed

Example:
```typescript
interface YourComponentProps {
    data: YourData[];
    onSelect: (item: YourData) => void;
}

export const YourComponent: React.FC<YourComponentProps> = ({ data, onSelect }) => {
    const [selected, setSelected] = useState<YourData | null>(null);

    const handleClick = useCallback((item: YourData) => {
        setSelected(item);
        onSelect(item);
    }, [onSelect]);

    return (
        <div className=""your-component"">
            {data.map(item => (
                <div key={item.id} onClick={() => handleClick(item)}>
                    {item.name}
                </div>
            ))}
        </div>
    );
};
```
";
    }

    private string GetEntityInstructions(CodeRequirements requirements)
    {
        return @"
Entity-specific requirements:
- Include primary key property (Id)
- Add navigation properties
- Use proper data types
- Add XML comments
- Include validation attributes
- Add CreatedAt/UpdatedAt timestamps
- Implement IEquatable if needed

Example:
```csharp
public class YourEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<RelatedEntity> RelatedItems { get; set; } = new List<RelatedEntity>();
}
```
";
    }

    private async Task<string> CallGeminiForCodeAsync(string prompt, CancellationToken cancellationToken)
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
                temperature = 0.4, // Balanced creativity and consistency
                maxOutputTokens = 8192, // Longer for code generation
                topP = 0.95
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

    private string ExtractCodeFromResponse(string response, string language)
    {
        // Try to extract code from markdown code blocks
        var codeBlockPattern = $@"```(?:{language}|csharp|typescript|cs|ts)?\s*(.*?)\s*```";
        var match = Regex.Match(response, codeBlockPattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);

        if (match.Success)
        {
            return match.Groups[1].Value.Trim();
        }

        // If no code block, return as is (might be plain code)
        return response.Trim();
    }

    private string DetermineFilePath(string fileType, CodeRequirements requirements)
    {
        var baseName = requirements.Context.GetValueOrDefault("description", "Generated")
            .Replace(" ", "")
            .Split(' ')[0];

        return fileType switch
        {
            "Controller" => $"Controllers/{baseName}Controller.cs",
            "Service" => $"Services/{baseName}Service.cs",
            "ServiceInterface" => $"Services/Interfaces/I{baseName}Service.cs",
            "DTO" => $"Models/{baseName}Dto.cs",
            "Entity" => $"Models/{baseName}.cs",
            "Configuration" => $"Data/Configurations/{baseName}Configuration.cs",
            "Component" => $"Components/{baseName}.tsx",
            "Props" => $"Components/{baseName}Props.ts",
            _ => $"Generated/{baseName}.cs"
        };
    }

    private string BuildFixPrompt(GeneratedCode generatedCode, List<string> errors)
    {
        var filesCode = string.Join("\n\n", generatedCode.Files.Select(f =>
            $"// File: {f.FilePath}\n{f.Content}"));

        return $@"The following code has compilation errors. Fix them while preserving the logic and structure.

Code:
{filesCode}

Compilation Errors:
{string.Join("\n", errors.Select((e, i) => $"{i + 1}. {e}"))}

Provide the fixed code for each file. Maintain the same file structure and names.
";
    }

    private GeneratedCode ParseFixedCode(string fixedCodeText, GeneratedCode originalCode)
    {
        // Simple implementation - can be enhanced
        var fixedCode = new GeneratedCode
        {
            TaskId = originalCode.TaskId,
            WorkerId = originalCode.WorkerId,
            Files = new List<GeneratedFile>()
        };

        // Extract fixed files (simplified - real implementation would be more robust)
        foreach (var originalFile in originalCode.Files)
        {
            var fixedContent = ExtractCodeFromResponse(fixedCodeText, originalFile.Language);
            fixedCode.Files.Add(new GeneratedFile
            {
                FilePath = originalFile.FilePath,
                FileType = originalFile.FileType,
                Content = fixedContent,
                Language = originalFile.Language,
                LineCount = fixedContent.Split('\n').Length
            });
        }

        return fixedCode;
    }
}
