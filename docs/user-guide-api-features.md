# AICompanion API - User Guide

This guide shows how to use the AICompanion API features for programming support and code assistance.

## Quick Start

### 1. Start the API Server

```bash
cd C:\Users\Admin\source\PJ_2025\AICompanion
dotnet run --project src/AICompanion.API
```

The API will start at `http://localhost:5000`

### 2. Open Swagger UI

Visit: http://localhost:5000/swagger

This provides an interactive interface to test all API endpoints.

---

## Feature 1: Chat with AI Assistant

Get programming help, code explanations, and critical thinking assistance.

### Simple Question

```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{"question": "How do I implement a singleton pattern in C#?"}'
```

### Conversation with History

```bash
curl -X POST http://localhost:5000/api/chat/message \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Can you review this code for bugs?",
    "history": [
      {"role": "user", "content": "I am building a REST API"},
      {"role": "assistant", "content": "Great! What technology are you using?"}
    ]
  }'
```

### Custom System Prompt

```bash
curl -X POST http://localhost:5000/api/chat/message \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Review my authentication implementation",
    "systemPrompt": "You are a security expert. Focus on OWASP top 10 vulnerabilities."
  }'
```

---

## Feature 2: Code Analysis

Read, search, and analyze your codebase.

### Read a File

```bash
curl "http://localhost:5000/api/code/read?path=C:/path/to/file.cs"
```

**Response:**
```json
{
  "path": "C:/path/to/file.cs",
  "content": "using System;...",
  "language": "csharp",
  "lineCount": 150,
  "size": 4096
}
```

### Find Files by Pattern

```bash
# Find all C# files
curl "http://localhost:5000/api/code/glob?pattern=**/*.cs&basePath=C:/myproject"

# Find all TypeScript files in src folder
curl "http://localhost:5000/api/code/glob?pattern=src/**/*.ts"
```

### Search Code Content

```bash
curl -X POST http://localhost:5000/api/code/search \
  -H "Content-Type: application/json" \
  -d '{
    "pattern": "public class.*Controller",
    "filePattern": "**/*.cs",
    "useRegex": true,
    "maxResults": 50
  }'
```

**Response:**
```json
[
  {
    "filePath": "Controllers/UserController.cs",
    "lineNumber": 10,
    "lineContent": "public class UserController : ControllerBase",
    "matchedText": "public class UserController"
  }
]
```

### Parse File Structure

Get classes, methods, and symbols from a file.

```bash
curl "http://localhost:5000/api/code/parse?path=C:/myproject/Services/UserService.cs"
```

**Response:**
```json
{
  "filePath": "UserService.cs",
  "language": "csharp",
  "symbols": [
    {"name": "UserService", "kind": "Class", "startLine": 10},
    {"name": "GetUserAsync", "kind": "Method", "startLine": 25}
  ],
  "imports": ["using System;", "using System.Linq;"]
}
```

### Analyze Entire Project

```bash
curl "http://localhost:5000/api/code/project?path=C:/myproject"
```

**Response:**
```json
{
  "rootPath": "C:/myproject",
  "projectType": "dotnet",
  "languages": ["csharp", "json", "xml"],
  "totalLines": 15420,
  "totalSize": 524288,
  "fileCountByType": {
    ".cs": 85,
    ".json": 12,
    ".xml": 5
  }
}
```

### Get AI Code Explanation

```bash
curl -X POST http://localhost:5000/api/code/explain \
  -H "Content-Type: application/json" \
  -d '{
    "code": "public async Task<T> RetryAsync<T>(Func<Task<T>> action, int maxRetries = 3) { ... }",
    "language": "csharp"
  }'
```

---

## Feature 3: Memory & Learning

Record problems you've solved and insights for future reference.

### Record a Problem

```bash
curl -X POST http://localhost:5000/api/memory/problem \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Database connection timeout in production",
    "description": "SQL Server connection times out after 30 seconds under heavy load",
    "context": {
      "environment": "production",
      "database": "SqlServer",
      "errorCode": "ETIMEDOUT"
    }
  }'
```

**Response:**
```json
{"id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"}
```

### Record a Solution

```bash
curl -X POST http://localhost:5000/api/memory/solution \
  -H "Content-Type: application/json" \
  -d '{
    "problemId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "solution": "Increased connection pool size to 200 and added retry logic with exponential backoff. Also enabled connection pooling in the connection string."
  }'
```

### Record an Insight

```bash
curl -X POST http://localhost:5000/api/memory/insight \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Always use connection pooling in production",
    "insight": "Connection pooling significantly reduces latency. Default pool size is often too small for production workloads.",
    "tags": ["database", "performance", "production"]
  }'
```

### Search Memory

```bash
curl "http://localhost:5000/api/memory/search?query=database%20connection&limit=5"
```

**Response:**
```json
[
  {
    "id": "...",
    "type": "Problem",
    "title": "Database connection timeout in production",
    "content": "SQL Server connection times out...",
    "importanceScore": 0.7,
    "createdAt": "2025-12-19T10:30:00Z"
  }
]
```

### Get Relevant Context for Task

When starting a new task, get relevant past experiences:

```bash
curl "http://localhost:5000/api/memory/context?task=optimize%20database%20queries"
```

### Get Daily Summary

```bash
curl "http://localhost:5000/api/memory/summary/2025-12-19"
```

---

## Feature 4: Real-Time Chat (SignalR)

For real-time streaming responses, use SignalR hubs.

### JavaScript/TypeScript Client

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/chat")
    .build();

// Listen for streaming response
connection.on("ResponseChunk", (chunk) => {
    console.log(chunk); // Print each chunk as it arrives
});

connection.on("ResponseComplete", (fullResponse) => {
    console.log("Complete:", fullResponse);
});

// Start connection and send message
await connection.start();
await connection.invoke("SendMessage", "Explain async/await in C#");
```

### C# Client

```csharp
var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5000/hubs/chat")
    .Build();

connection.On<string>("ResponseChunk", chunk => Console.Write(chunk));
connection.On<string>("ResponseComplete", response => Console.WriteLine("\nDone!"));

await connection.StartAsync();
await connection.InvokeAsync("SendMessage", "How do I implement dependency injection?");
```

---

## Feature 5: Code Hub (Real-Time Analysis)

### Analyze File in Real-Time

```javascript
const codeConnection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5000/hubs/code")
    .build();

codeConnection.on("FileAnalyzed", (structure) => {
    console.log("Symbols:", structure.symbols);
});

await codeConnection.start();
await codeConnection.invoke("AnalyzeFile", "C:/myproject/Program.cs");
```

### Get AI Code Review

```javascript
codeConnection.on("ResponseChunk", chunk => console.write(chunk));
codeConnection.on("ResponseComplete", () => console.log("\nReview complete"));

await codeConnection.invoke("ReviewCode", `
public void ProcessData(string data) {
    var result = data.Split(',');
    File.WriteAllText("output.txt", result[0]);
}
`, "csharp");
```

### Execute Command

```javascript
codeConnection.on("CommandResult", (result) => {
    console.log("Exit code:", result.exitCode);
    console.log("Output:", result.standardOutput);
});

await codeConnection.invoke("ExecuteCommand", "dotnet build");
```

---

## Practical Use Cases

### Use Case 1: Debug an Error

1. Record the problem:
```bash
curl -X POST http://localhost:5000/api/memory/problem \
  -d '{"title": "NullReferenceException in OrderService", "description": "..."}'
```

2. Search for similar issues:
```bash
curl "http://localhost:5000/api/memory/search?query=NullReferenceException"
```

3. Ask AI for help:
```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -d '{"question": "How do I fix NullReferenceException when accessing nested objects?"}'
```

4. Record the solution:
```bash
curl -X POST http://localhost:5000/api/memory/solution \
  -d '{"problemId": "...", "solution": "Used null-conditional operator (?.) ..."}'
```

### Use Case 2: Understand a Codebase

1. Analyze project structure:
```bash
curl "http://localhost:5000/api/code/project?path=C:/unknown-project"
```

2. Find entry points:
```bash
curl -X POST http://localhost:5000/api/code/search \
  -d '{"pattern": "static void Main", "filePattern": "**/*.cs"}'
```

3. Get AI explanation of key files:
```bash
curl -X POST http://localhost:5000/api/code/explain \
  -d '{"code": "...", "language": "csharp"}'
```

### Use Case 3: Code Review

1. Read the file:
```bash
curl "http://localhost:5000/api/code/read?path=C:/project/NewFeature.cs"
```

2. Get AI review via SignalR:
```javascript
await codeConnection.invoke("ReviewCode", fileContent, "csharp");
```

---

## Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ANTHROPIC_API_KEY` | Claude API key | Required |
| `ASPNETCORE_URLS` | API listen URL | http://localhost:5000 |

## Troubleshooting

### API Key Not Set

```
Error: Claude API key not configured
```

**Solution:** Set the environment variable:
```bash
set ANTHROPIC_API_KEY=your-key-here
```

### Connection Refused

```
Error: Connection refused at localhost:5000
```

**Solution:** Make sure the API is running:
```bash
dotnet run --project src/AICompanion.API
```

### CORS Errors (Browser)

The API allows all origins by default. If you still get CORS errors, check that you're using the correct URL.

---

## API Reference Summary

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/chat/ask` | POST | Simple Q&A |
| `/api/chat/message` | POST | Chat with history |
| `/api/code/read` | GET | Read file content |
| `/api/code/glob` | GET | Find files by pattern |
| `/api/code/search` | POST | Search code content |
| `/api/code/parse` | GET | Parse file structure |
| `/api/code/project` | GET | Analyze project |
| `/api/code/explain` | POST | AI code explanation |
| `/api/memory/problem` | POST | Record problem |
| `/api/memory/solution` | POST | Record solution |
| `/api/memory/insight` | POST | Record insight |
| `/api/memory/search` | GET | Search memory |
| `/api/memory/context` | GET | Get relevant context |
| `/hubs/chat` | SignalR | Real-time chat |
| `/hubs/code` | SignalR | Real-time code analysis |
