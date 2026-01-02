# AICompanion Code Analysis - User Manual

The Code Analysis API enables reading, searching, parsing, and understanding codebases programmatically.

---

## Quick Start

```bash
# Start API
dotnet run --project src/AICompanion.API

# Read a file
curl "http://localhost:5000/api/code/read?path=C:/myproject/Program.cs"

# Find all C# files
curl "http://localhost:5000/api/code/glob?pattern=**/*.cs&basePath=C:/myproject"

# Search for a pattern
curl -X POST http://localhost:5000/api/code/search \
  -H "Content-Type: application/json" \
  -d '{"pattern": "public class"}'
```

---

## Endpoints

### GET /api/code/read

Read file content with metadata.

**Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `path` | string | Yes | Absolute path to file |

**Request:**
```
GET /api/code/read?path=C:/myproject/Services/UserService.cs
```

**Response:**
```json
{
  "path": "C:/myproject/Services/UserService.cs",
  "content": "using System;\n\nnamespace MyApp.Services\n{\n    public class UserService...",
  "language": "csharp",
  "size": 2048,
  "lastModified": "2025-12-19T10:30:00Z",
  "lineCount": 85,
  "encoding": "utf-8"
}
```

**PowerShell Example:**
```powershell
$path = [System.Uri]::EscapeDataString("C:\myproject\Program.cs")
Invoke-RestMethod "http://localhost:5000/api/code/read?path=$path"
```

---

### GET /api/code/glob

Find files matching a glob pattern.

**Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `pattern` | string | Yes | Glob pattern (e.g., `**/*.cs`) |
| `basePath` | string | No | Base directory (default: current dir) |

**Request:**
```
GET /api/code/glob?pattern=**/*.cs&basePath=C:/myproject
```

**Response:**
```json
[
  "C:/myproject/Program.cs",
  "C:/myproject/Services/UserService.cs",
  "C:/myproject/Controllers/UserController.cs"
]
```

**Pattern Examples:**
| Pattern | Matches |
|---------|---------|
| `*.cs` | C# files in current directory |
| `**/*.cs` | All C# files recursively |
| `src/**/*.ts` | TypeScript files in src folder |
| `**/*Controller.cs` | All controller files |
| `*.{cs,js,ts}` | C#, JavaScript, and TypeScript files |

---

### POST /api/code/search

Search file contents using regex or literal patterns.

**Request Body:**
```json
{
  "pattern": "public class.*Service",
  "filePattern": "**/*.cs",
  "caseSensitive": false,
  "useRegex": true,
  "maxResults": 100
}
```

**Parameters:**
| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `pattern` | string | Required | Search pattern |
| `filePattern` | string | `**/*` | File glob filter |
| `caseSensitive` | bool | false | Case sensitivity |
| `useRegex` | bool | false | Use regex matching |
| `maxResults` | int | 100 | Maximum results |

**Response:**
```json
[
  {
    "filePath": "C:/myproject/Services/UserService.cs",
    "lineNumber": 10,
    "lineContent": "    public class UserService : IUserService",
    "matchedText": "public class UserService",
    "contextStart": 8,
    "contextEnd": 12
  },
  {
    "filePath": "C:/myproject/Services/OrderService.cs",
    "lineNumber": 8,
    "lineContent": "    public class OrderService : IOrderService",
    "matchedText": "public class OrderService",
    "contextStart": 6,
    "contextEnd": 10
  }
]
```

**Search Examples:**

Find all TODO comments:
```json
{"pattern": "TODO:", "filePattern": "**/*.cs"}
```

Find all public methods:
```json
{"pattern": "public.*\\(.*\\)", "useRegex": true}
```

Find all async methods:
```json
{"pattern": "async Task", "filePattern": "**/*.cs"}
```

Find specific variable:
```json
{"pattern": "connectionString", "caseSensitive": true}
```

---

### GET /api/code/parse

Parse file and extract code structure (classes, methods, symbols).

**Request:**
```
GET /api/code/parse?path=C:/myproject/Services/UserService.cs
```

**Response:**
```json
{
  "filePath": "C:/myproject/Services/UserService.cs",
  "language": "csharp",
  "symbols": [
    {
      "name": "UserService",
      "kind": "Class",
      "startLine": 10,
      "endLine": 85,
      "children": [
        {
          "name": "GetUserAsync",
          "kind": "Method",
          "startLine": 15,
          "endLine": 25
        },
        {
          "name": "CreateUserAsync",
          "kind": "Method",
          "startLine": 27,
          "endLine": 45
        }
      ]
    }
  ],
  "imports": [
    "using System;",
    "using System.Threading.Tasks;",
    "using MyApp.Models;"
  ],
  "exports": []
}
```

**Symbol Kinds:**
| Kind | Description |
|------|-------------|
| Namespace | Namespace declaration |
| Class | Class definition |
| Interface | Interface definition |
| Struct | Struct definition |
| Enum | Enum definition |
| Method | Method/function |
| Property | Property |
| Field | Field/variable |
| Constructor | Constructor |

---

### GET /api/code/project

Analyze entire project structure.

**Request:**
```
GET /api/code/project?path=C:/myproject
```

**Response:**
```json
{
  "rootPath": "C:/myproject",
  "projectType": "dotnet",
  "languages": ["csharp", "json", "xml"],
  "files": [
    {
      "path": "C:/myproject/Program.cs",
      "relativePath": "Program.cs",
      "language": "csharp",
      "size": 1024,
      "lineCount": 42
    }
  ],
  "fileCountByType": {
    ".cs": 25,
    ".json": 5,
    ".xml": 3
  },
  "totalSize": 102400,
  "totalLines": 3500
}
```

**Project Types Detected:**
| Type | Detection |
|------|-----------|
| dotnet | `*.sln` or `*.csproj` |
| node | `package.json` |
| rust | `Cargo.toml` |
| go | `go.mod` |
| python | `requirements.txt` |
| java | `pom.xml` |

---

### GET /api/code/symbols

Find symbols by name across the project.

**Request:**
```
GET /api/code/symbols?query=UserService&path=C:/myproject
```

**Response:**
```json
[
  {
    "name": "UserService",
    "kind": "Class",
    "startLine": 10,
    "documentation": "Service for user management"
  },
  {
    "name": "IUserService",
    "kind": "Interface",
    "startLine": 5
  }
]
```

---

### POST /api/code/context

Build code context for AI consumption.

**Request:**
```json
{
  "query": "user authentication",
  "rootPath": "C:/myproject",
  "maxTokens": 4000
}
```

**Response:**
```json
{
  "query": "user authentication",
  "relevantFiles": [
    {
      "path": "C:/myproject/Services/AuthService.cs",
      "language": "csharp",
      "lineCount": 120
    }
  ],
  "relevantSymbols": [
    {"name": "AuthService", "kind": "Class"},
    {"name": "ValidateTokenAsync", "kind": "Method"}
  ],
  "totalTokens": 3500,
  "formattedContext": "### AuthService.cs:25\n```csharp\npublic async Task<bool> ValidateTokenAsync..."
}
```

---

### POST /api/code/explain

Get AI explanation of code.

**Request:**
```json
{
  "code": "public async Task<T> RetryAsync<T>(Func<Task<T>> action, int maxRetries = 3)\n{\n    for (int i = 0; i < maxRetries; i++)\n    {\n        try { return await action(); }\n        catch { if (i == maxRetries - 1) throw; }\n    }\n    throw new Exception();\n}",
  "language": "csharp"
}
```

**Response:**
```json
{
  "explanation": "This method implements a retry pattern for async operations...\n\n**What it does:**\n1. Takes a function that returns Task<T>\n2. Attempts to execute it up to maxRetries times\n3. If all attempts fail, throws the last exception\n\n**Key concepts:**\n- Generic method with type parameter T\n- Async/await pattern\n- Exception handling with retry logic\n\n**Potential improvements:**\n- Add delay between retries\n- Use exponential backoff\n- Accept specific exception types"
}
```

---

## Supported Languages

| Extension | Language | Parsing Support |
|-----------|----------|-----------------|
| .cs, .csx | C# | Full (symbols, imports) |
| .ts, .tsx | TypeScript | Full |
| .js, .jsx | JavaScript | Full |
| .py | Python | Imports only |
| .java | Java | Basic |
| .go | Go | Basic |
| .rs | Rust | Basic |
| .cpp, .c, .h | C/C++ | Basic |
| .rb | Ruby | Basic |
| .php | PHP | Basic |
| .swift | Swift | Basic |
| .kt | Kotlin | Basic |
| .sql | SQL | None |
| .html | HTML | None |
| .css, .scss | CSS | None |
| .json | JSON | None |
| .yaml, .yml | YAML | None |
| .md | Markdown | None |
| .xml, .xaml | XML | None |

---

## Use Cases

### Use Case 1: Find All Controllers

```bash
curl -X POST http://localhost:5000/api/code/search \
  -H "Content-Type: application/json" \
  -d '{
    "pattern": "class.*Controller",
    "filePattern": "**/*Controller.cs",
    "useRegex": true
  }'
```

### Use Case 2: Understand a Codebase

```bash
# Get project overview
curl "http://localhost:5000/api/code/project?path=C:/unknown-project"

# Find entry points
curl -X POST http://localhost:5000/api/code/search \
  -d '{"pattern": "static void Main"}'

# Parse main file
curl "http://localhost:5000/api/code/parse?path=C:/unknown-project/Program.cs"
```

### Use Case 3: Find Where Something Is Used

```bash
curl -X POST http://localhost:5000/api/code/search \
  -H "Content-Type: application/json" \
  -d '{
    "pattern": "UserService",
    "filePattern": "**/*.cs"
  }'
```

### Use Case 4: Audit for Security Issues

```bash
# Find SQL queries
curl -X POST http://localhost:5000/api/code/search \
  -d '{"pattern": "ExecuteSql|FromSqlRaw", "useRegex": true}'

# Find password handling
curl -X POST http://localhost:5000/api/code/search \
  -d '{"pattern": "password", "caseSensitive": false}'

# Find file operations
curl -X POST http://localhost:5000/api/code/search \
  -d '{"pattern": "File\\.(Write|Read|Delete)", "useRegex": true}'
```

### Use Case 5: Generate Documentation

```bash
# Get all public classes
curl -X POST http://localhost:5000/api/code/search \
  -d '{"pattern": "public class", "filePattern": "**/*.cs"}'

# Parse each class for methods
curl "http://localhost:5000/api/code/parse?path=C:/myproject/Services/UserService.cs"
```

---

## Exclusions

These directories are automatically excluded from search:
- `node_modules/`
- `bin/`
- `obj/`
- `.git/`
- `packages/`
- `vendor/`

---

## Performance Tips

1. **Use specific patterns**: `src/**/*.cs` instead of `**/*`
2. **Limit results**: Set `maxResults` to avoid large responses
3. **Use file patterns**: Filter files before content search
4. **Cache results**: Store project structure locally
5. **Incremental search**: Search specific directories first

---

## PowerShell Helpers

```powershell
function Find-Code {
    param(
        [string]$Pattern,
        [string]$FilePattern = "**/*"
    )
    $body = @{
        pattern = $Pattern
        filePattern = $FilePattern
        maxResults = 50
    } | ConvertTo-Json
    Invoke-RestMethod -Uri "http://localhost:5000/api/code/search" -Method Post -Body $body -ContentType "application/json"
}

function Get-ProjectInfo {
    param([string]$Path)
    $encodedPath = [System.Uri]::EscapeDataString($Path)
    Invoke-RestMethod "http://localhost:5000/api/code/project?path=$encodedPath"
}

# Usage:
# Find-Code "TODO:" "**/*.cs"
# Get-ProjectInfo "C:\myproject"
```
