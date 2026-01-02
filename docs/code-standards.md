# Code Standards & Development Guidelines

## Overview

This document defines code standards, conventions, and best practices for the AICompanion project. Enforced via .editorconfig, code review, and automated tooling.

**Last Updated**: 2025-12-18
**Applicable To**: C#, XAML, XML, JSON configuration files

## Naming Conventions

### Pascal Case (PascalCase)
Used for public identifiers:
- **Classes**: `public class MainWindowViewModel`
- **Interfaces**: `public interface IDialogService`
- **Methods**: `public void ShowMessage()`
- **Properties**: `public string Title { get; set; }`
- **Constants**: `public const string DefaultTitle = "AICompanion"`
- **Namespaces**: `AICompanion.App.ViewModels`
- **Enums**: `public enum WindowState { Minimized, Normal, Maximized }`

### camelCase (camelCase)
Used for private/internal identifiers:
- **Private fields**: `private string _title`
- **Parameters**: `public void SetTitle(string newTitle)`
- **Local variables**: `var messageCount = 0`
- **Method parameters**: `public void Configure(IServiceCollection services)`

### Underscore Prefix
Private instance fields use leading underscore:
```csharp
private readonly ILogger _logger;
private string _statusMessage = "Ready";
private readonly ServiceProvider _serviceProvider;
```

### Hungarian Notation
**NOT Used** - Naming conveys type through context and IDE intellisense.

## C# Language Features

### Nullable Reference Types
**Enabled globally** via `.editorconfig`:
```xml
<Nullable>enable</Nullable>
```

**Rules**:
- Reference types non-nullable by default
- Use `?` for optional references: `string? maybeNull`
- Use `!` operator only when certain: `_logger!`
- Null coalescing: `value ?? defaultValue`

**Example**:
```csharp
public string? GetMessage()
{
    return _statusMessage != null ? _statusMessage : null;
}
```

### File-Scoped Namespaces
**Required** - All files use file-scoped namespace declarations:

```csharp
// ✅ Correct
namespace AICompanion.App.ViewModels;

public class MainWindowViewModel { }
```

```csharp
// ❌ Incorrect
namespace AICompanion.App.ViewModels
{
    public class MainWindowViewModel { }
}
```

**Convention**: `namespace [RootNamespace].[FolderPath.DotSeparated];`

### Implicit Usings
**Enabled** - Reduces boilerplate for common namespaces:
```xml
<ImplicitUsings>enable</ImplicitUsings>
```

**Standard Implicit Usings** (auto-included):
- `System`
- `System.Collections.Generic`
- `System.Linq`
- `System.Threading.Tasks`

**Explicit usings still required** for non-standard namespaces.

### Primary Constructors
**Preferred** (C# 12) when all parameters become readonly fields:

```csharp
// ✅ Preferred
public partial class MainWindowViewModel(ILogger logger) : ViewModelBase
{
    private readonly ILogger _logger = logger;
}

// ❌ Less preferred
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ILogger _logger;

    public MainWindowViewModel(ILogger logger)
    {
        _logger = logger;
    }
}
```

### Var Keyword
**Encouraged** per .editorconfig configuration:

```csharp
// ✅ Correct - Type obvious from right side
var services = new ServiceCollection();
var count = GetItemCount();
var messages = _items.Where(x => x.IsValid).ToList();

// ⚠️ Less clear - Type not obvious
var result = ProcessData();  // What type is result?
```

**Guidelines**:
- Use `var` when type is apparent from assignment
- Use explicit type when instantiating generic types with long names
- Use explicit type for return values when unclear

### Expression-Bodied Members

**Single-line Properties** - Use expression body:
```csharp
// ✅ Correct
public string Title => _title;
public bool IsValid => _statusMessage?.Length > 0;

// ❌ Incorrect
public string Title
{
    get { return _title; }
}
```

**Single-line Methods** - Use expression body:
```csharp
// ✅ Correct
private void LogStartup() => _logger.Information("Startup complete");

// ❌ Incorrect
private void LogStartup()
{
    _logger.Information("Startup complete");
}
```

**Multi-line Properties/Methods** - Use block body:
```csharp
// ✅ Correct
public void Configure(IServiceCollection services)
{
    services.AddSingleton<ILogger>(Log.Logger);
    services.AddAICompanionServices();
}

// ❌ Incorrect
public void Configure(IServiceCollection services) =>
{
    services.AddSingleton<ILogger>(Log.Logger);
    services.AddAICompanionServices();
};
```

### Pattern Matching

**Prefer pattern matching** over type checking:

```csharp
// ✅ Correct - Pattern matching
if (result is not null)
{
    Process(result);
}

// ❌ Avoid - Explicit null check
if (result != null)
{
    Process(result);
}
```

**Type pattern with is/as**:
```csharp
// ✅ Preferred
if (obj is MainWindowViewModel viewModel)
{
    viewModel.ShowAbout();
}

// ❌ Avoid
var viewModel = obj as MainWindowViewModel;
if (viewModel != null)
{
    viewModel.ShowAbout();
}
```

### Null-Conditional Operators
**Use `?.` and `??`**:

```csharp
// ✅ Correct - Null-safe
string? title = _viewModel?.Title;
string displayTitle = _viewModel?.Title ?? "Untitled";

// ⚠️ Less safe
string? title = _viewModel == null ? null : _viewModel.Title;
```

## Code Structure

### Indentation & Formatting

**Per .editorconfig**:
- Indentation: 4 spaces (never tabs)
- Line endings: CRLF (Windows)
- Trim trailing whitespace: Yes
- Insert final newline: Yes

```csharp
// ✅ Correct
public class MyClass
{
    private string _field;

    public void Method()
    {
        if (_field != null)
        {
            DoSomething();
        }
    }
}
```

### Brace Placement

**All-true style** - Opening brace on new line:
```csharp
// ✅ Correct
public void Method()
{
    if (condition)
    {
        DoWork();
    }
    else
    {
        DoOtherWork();
    }
}

// ❌ Incorrect
public void Method() {
    if (condition) {
        DoWork();
    }
}
```

**One-liners** - Allowed for simple expressions:
```csharp
// ✅ Acceptable
if (x > 0) return x * 2;

// Better with braces for consistency
if (x > 0)
{
    return x * 2;
}
```

### Line Length
- **Soft limit**: 120 characters
- **Hard limit**: 150 characters
- Break long lines logically (method chains, parameters)

```csharp
// ✅ Correct - Broken logically
var results = _repository
    .GetItems()
    .Where(x => x.IsActive)
    .OrderBy(x => x.Name)
    .ToList();

// ✅ Correct - Long method call parameters
_logger.Information(
    "Processing item {ItemId} with status {Status}",
    itemId,
    status);
```

## Comments & Documentation

### XML Documentation Comments
**Required for all public types and members**:

```csharp
/// <summary>
/// Gets or sets the window title.
/// </summary>
public string Title { get; set; }

/// <summary>
/// Displays an about dialog with application information.
/// </summary>
/// <exception cref="InvalidOperationException">
/// Thrown when UI context is not available.
/// </exception>
public void ShowAbout()
{
    // Implementation
}

/// <summary>
/// Processes the provided message asynchronously.
/// </summary>
/// <param name="message">The message to process.</param>
/// <returns>True if processing succeeded; otherwise false.</returns>
public async Task<bool> ProcessMessageAsync(string message)
{
    // Implementation
}
```

### Inline Comments
**Comment the "why", not the "what"**:

```csharp
// ✅ Correct - Explains rationale
// Using IsBusy to prevent UI interaction during long operations
if (IsBusy)
{
    return;
}

// ❌ Incorrect - States the obvious
// Check if busy
if (IsBusy)
{
    return;
}
```

**Code clarity reduces comment need**:
```csharp
// ✅ Clear without comment
var activeMessages = messages.Where(m => m.IsActive).ToList();

// ❌ Needs comment because code is unclear
var am = msgs.Where(m => m.a).ToList();  // Get active messages
```

### TODO Comments
**Use sparingly with context**:
```csharp
// TODO: Phase 3 - Implement database persistence (see issue #42)
// Current implementation stores in memory only

// TODO: Optimize performance - queries executing slowly on large datasets
//       Consider adding indexes after schema stabilizes
```

## Async/Await Patterns

### Task Naming
Methods returning Task use `Async` suffix:

```csharp
// ✅ Correct
public async Task<bool> ProcessAsync()
{
    var result = await _service.FetchDataAsync();
    return result.IsValid;
}

// ❌ Incorrect
public Task<bool> Process()  // Misleading - async but doesn't say so
{
    return _service.FetchDataAsync();
}
```

### Async/Await Usage
**Always use async/await**, avoid Task.Run unless necessary:

```csharp
// ✅ Correct
public async Task ProcessAsync()
{
    await Task.Delay(1000);
    _logger.Information("Done");
}

// ❌ Avoid - Blocks thread unnecessarily
public void Process()
{
    Task.Delay(1000).Wait();
    _logger.Information("Done");
}
```

### ConfigureAwait
**Use `.ConfigureAwait(false)` in libraries**, optional in applications:

```csharp
// ✅ Library code - preserve context for tests
public async Task<Data> FetchAsync()
{
    var response = await _client.GetAsync("/api/data").ConfigureAwait(false);
    return await response.Content.ReadAsAsync<Data>().ConfigureAwait(false);
}

// ✅ Application code - context preservation not critical
var result = await _service.FetchAsync();  // ConfigureAwait optional
```

## MVVM Pattern Requirements

### ViewModel Base Class
All ViewModels inherit from `ViewModelBase`:

```csharp
namespace AICompanion.App.ViewModels;

public partial class MyViewModel : ViewModelBase
{
    public string Title { get; set; } = "Default Title";

    [RelayCommand]
    private void MyCommand()
    {
        // Command implementation
    }
}
```

### Property Binding
Use CommunityToolkit.Mvvm's `SetProperty` for notifications:

```csharp
// ✅ Correct - Uses SetProperty
private string _title = "Default";
public string Title
{
    get => _title;
    set => SetProperty(ref _title, value);
}

// ❌ Incorrect - Manual INotifyPropertyChanged
public event PropertyChangedEventHandler? PropertyChanged;
public string Title
{
    get => _title;
    set
    {
        _title = value;
        PropertyChanged?.Invoke(this, new(nameof(Title)));
    }
}
```

### Commands
Use RelayCommand attributes from CommunityToolkit.Mvvm:

```csharp
[RelayCommand]
private void ShowAbout()
{
    StatusMessage = "About this application...";
}

[RelayCommand]
private async Task ProcessAsync()
{
    IsBusy = true;
    try
    {
        await _service.ProcessAsync();
    }
    finally
    {
        IsBusy = false;
    }
}
```

## Dependency Injection Pattern

### Service Registration
Centralize in extension methods:

```csharp
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAICompanionServices(
        this IServiceCollection services)
    {
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();
        return services;
    }
}
```

### Constructor Injection
Receive dependencies through constructor:

```csharp
public class MyService
{
    private readonly ILogger _logger;
    private readonly IRepository _repository;

    public MyService(ILogger logger, IRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }
}
```

### Singleton Scope
Desktop app uses Singletons for application lifecycle:

```csharp
// Application startup
services.AddSingleton<ILogger>(Log.Logger);
services.AddSingleton<MainWindowViewModel>();
services.AddSingleton<MainWindow>();

// Resolve from Services
var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
```

## Error Handling

### Exceptions
**Throw meaningful exceptions** with context:

```csharp
// ✅ Correct - Context provided
if (string.IsNullOrEmpty(message))
{
    throw new ArgumentException("Message cannot be empty", nameof(message));
}

// ❌ Unclear
if (message == null)
{
    throw new Exception("Error");
}
```

### Logging Errors
**Always log exceptions** with full context:

```csharp
try
{
    await _service.ProcessAsync();
}
catch (HttpRequestException ex)
{
    _logger.Error(ex, "Failed to process request for item {ItemId}", itemId);
    throw;
}
```

### Using Statements
**Prefer using declarations** (C# 8+):

```csharp
// ✅ Preferred
using var stream = File.OpenRead("data.txt");
var content = await stream.ReadAsStringAsync();

// ⚠️ Older style
using (var stream = File.OpenRead("data.txt"))
{
    var content = await stream.ReadAsStringAsync();
}
```

## Testing Standards

### Unit Test Naming
**Pattern**: `MethodName_Scenario_ExpectedResult`

```csharp
[Fact]
public void Constructor_ShouldSetDefaultTitle()
{
    // Arrange
    var logger = new Mock<ILogger>();

    // Act
    var viewModel = new MainWindowViewModel(logger.Object);

    // Assert
    Assert.Equal("AICompanion", viewModel.Title);
}

[Fact]
public void Title_WhenSet_ShouldRaisePropertyChanged()
{
    // Arrange, Act, Assert
}
```

### AAA Pattern (Arrange-Act-Assert)
**Required for all unit tests**:

```csharp
[Fact]
public void ShowAboutCommand_ShouldUpdateStatusMessage()
{
    // Arrange
    var logger = new Mock<ILogger>();
    var viewModel = new MainWindowViewModel(logger.Object);

    // Act
    viewModel.ShowAboutCommand.Execute(null);

    // Assert
    viewModel.StatusMessage.Should().Be("AICompanion - Your Intelligent Work Companion");
}
```

### Test Dependencies
- **xUnit**: Test framework
- **Moq**: Mocking framework
- **FluentAssertions**: Fluent assertion library

### Assertion Style
**Use FluentAssertions** for readability:

```csharp
// ✅ Correct - Fluent
_viewModel.Title.Should().Be("AICompanion");
_viewModel.IsBusy.Should().BeTrue();
result.Should().NotBeNull().And.HaveCount(5);

// ❌ Less readable
Assert.Equal("AICompanion", _viewModel.Title);
Assert.True(_viewModel.IsBusy);
```

## Project Organization

### Folder Structure
```
src/AICompanion.App/
├── Core/                          # Infrastructure & base classes
│   ├── ServiceCollectionExtensions.cs
│   └── ViewModelBase.cs
├── ViewModels/                    # UI logic
│   └── MainWindowViewModel.cs
├── Views/                         # UI definitions
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
├── Services/                      # Business logic (add in Phase 2+)
├── Models/                        # Data models
├── App.xaml
├── App.xaml.cs
└── AICompanion.App.csproj
```

### File Naming
- **Classes**: PascalCase matching class name
- **XAML Files**: PascalCase, `.xaml` extension
- **Code-behind**: Same name as XAML + `.cs`
- **Test Files**: `[ClassName]Tests.cs`

## Performance Considerations

### Async on Main Thread
**Never block main thread**:
```csharp
// ❌ Wrong - Blocks UI
var result = _service.GetDataAsync().Result;

// ✅ Correct - Async all the way
var result = await _service.GetDataAsync();
```

### Collection Initialization
**Use appropriate types**:
```csharp
// ✅ Correct - List when mutable
var items = new List<Item> { item1, item2 };

// ✅ Correct - Array when fixed
var array = new[] { 1, 2, 3 };

// ✅ Correct - Lazy evaluation
var query = items.Where(x => x.IsActive);

// ❌ Wrong - Unnecessary materialization
var allResults = items.ToList();  // Then filter
var filtered = allResults.Where(x => x.IsActive);
```

## Security Guidelines

### Sensitive Data Logging
**Never log passwords, tokens, or secrets**:

```csharp
// ✅ Correct - Redacted
_logger.Information("Authentication attempt for user {UserId}", userId);

// ❌ Incorrect - Exposes secrets
_logger.Information("Auth token: {Token}", authToken);
```

### Input Validation
**Always validate external input**:

```csharp
public void SetTitle(string title)
{
    if (string.IsNullOrWhiteSpace(title))
    {
        throw new ArgumentException("Title cannot be empty", nameof(title));
    }

    Title = title;
}
```

### API Key Management
**Use secure storage**, never hardcode:

```csharp
// ✅ Correct - From environment
var apiKey = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")
    ?? throw new InvalidOperationException("API key not configured");

// ❌ Wrong - Hardcoded
var apiKey = "sk-...secret-key...";
```

## Refactoring Guidelines

### When to Refactor
1. Code is duplicated (DRY violation)
2. Method/class is too large (SRP violation)
3. Naming is unclear
4. Testing is difficult
5. Performance is suboptimal

### Before Refactoring
- Ensure tests pass (safety net)
- Have tests for the code being refactored
- Make one logical change at a time
- Run tests after each change

### Extract Method
```csharp
// Before
private void OnStartup()
{
    Log.Logger = new LoggerConfiguration().MinimumLevel.Debug()...
    var services = new ServiceCollection();
    services.AddSingleton(Log.Logger);
    services.AddAICompanionServices();
    _serviceProvider = services.BuildServiceProvider();
}

// After
private void OnStartup()
{
    ConfigureLogging();
    var services = BuildServices();
    _serviceProvider = services.BuildServiceProvider();
}

private void ConfigureLogging() => Log.Logger = new LoggerConfiguration()...

private ServiceCollection BuildServices()
{
    var services = new ServiceCollection();
    services.AddSingleton(Log.Logger);
    services.AddAICompanionServices();
    return services;
}
```

## Code Review Checklist

- [ ] Code follows naming conventions (Pascal/camelCase)
- [ ] File-scoped namespaces used
- [ ] Nullable reference types handled properly
- [ ] Async/await used correctly (no `.Result` or `.Wait()`)
- [ ] XML documentation on public members
- [ ] No hardcoded values/magic numbers
- [ ] Error handling present
- [ ] Unit tests included with >80% coverage
- [ ] No console.WriteLine (use Serilog)
- [ ] No commented-out code
- [ ] Performance considered (LINQ materialization, loops)
- [ ] Security validated (no secrets in code/logs)

## Enforcement

### EditorConfig
Automatically enforced via `.editorconfig`:
- File-scoped namespaces
- Var preferences
- Expression-bodied members
- Null-checking patterns
- Brace placement
- Indentation and line endings

### Code Analysis
- Built-in .NET analyzers
- StyleCop.Analyzers (future enhancement)
- SonarAnalyzer (future enhancement)

### Manual Review
- Architecture and design patterns
- Business logic correctness
- Performance implications
- Security vulnerabilities
- Test quality

## References

- [Codebase Summary](./codebase-summary.md) - Project structure
- [C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [Microsoft C# Style Rules](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/style-rules/)
- [EditorConfig Documentation](https://editorconfig.org/)
