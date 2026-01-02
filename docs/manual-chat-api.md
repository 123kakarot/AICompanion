# AICompanion Chat API - User Manual

The Chat API provides AI-powered conversation capabilities for programming help, code explanations, and critical thinking assistance.

---

## Quick Start

### 1. Start the API
```bash
dotnet run --project src/AICompanion.API
```

### 2. Set API Key
```bash
# Windows
set ANTHROPIC_API_KEY=your-api-key

# PowerShell
$env:ANTHROPIC_API_KEY = "your-api-key"
```

### 3. Test
```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{"question": "Hello!"}'
```

---

## Endpoints

### POST /api/chat/ask

Simple question-answer endpoint. No conversation history.

**Request:**
```json
{
  "question": "What is dependency injection?"
}
```

**Response:**
```json
{
  "message": "Dependency injection (DI) is a design pattern...",
  "tokensUsed": 150
}
```

**PowerShell Example:**
```powershell
$body = @{ question = "How do I use LINQ in C#?" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5000/api/chat/ask" -Method Post -Body $body -ContentType "application/json"
```

**curl Example:**
```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{"question": "Explain async/await in C#"}'
```

---

### POST /api/chat/message

Full conversation with history and optional custom system prompt.

**Request:**
```json
{
  "message": "Can you review this code for bugs?",
  "systemPrompt": "You are an expert code reviewer.",
  "history": [
    {
      "role": "user",
      "content": "I'm building a REST API in C#"
    },
    {
      "role": "assistant",
      "content": "Great! What framework are you using?"
    }
  ]
}
```

**Response:**
```json
{
  "message": "I'd be happy to review your code...",
  "tokensUsed": 250
}
```

---

## Use Cases

### Use Case 1: Programming Q&A

Ask any programming question:

```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{"question": "What is the difference between abstract class and interface in C#?"}'
```

### Use Case 2: Code Explanation

Get explanation for code snippets:

```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{
    "question": "Explain this code:\n\npublic async Task<T> RetryAsync<T>(Func<Task<T>> action, int maxRetries = 3)\n{\n    for (int i = 0; i < maxRetries; i++)\n    {\n        try { return await action(); }\n        catch { if (i == maxRetries - 1) throw; }\n    }\n    throw new Exception();\n}"
  }'
```

### Use Case 3: Debugging Help

Get help with errors:

```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{
    "question": "I am getting NullReferenceException when calling user.Profile.Name. How do I fix this?"
  }'
```

### Use Case 4: Architecture Advice

Get design recommendations:

```bash
curl -X POST http://localhost:5000/api/chat/ask \
  -H "Content-Type: application/json" \
  -d '{
    "question": "I need to design a microservices architecture for an e-commerce platform. What services should I have?"
  }'
```

### Use Case 5: Code Review

Request code review with custom prompt:

```bash
curl -X POST http://localhost:5000/api/chat/message \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Review this code:\n\npublic void ProcessData(string data) {\n  var result = data.Split(\",\");\n  File.WriteAllText(\"output.txt\", result[0]);\n}",
    "systemPrompt": "You are a security expert. Focus on OWASP vulnerabilities and best practices."
  }'
```

### Use Case 6: Multi-turn Conversation

Build up context through multiple exchanges:

```bash
# First message
curl -X POST http://localhost:5000/api/chat/message \
  -H "Content-Type: application/json" \
  -d '{
    "message": "I want to build a REST API for user management"
  }'

# Second message with history
curl -X POST http://localhost:5000/api/chat/message \
  -H "Content-Type: application/json" \
  -d '{
    "message": "What endpoints should I create?",
    "history": [
      {"role": "user", "content": "I want to build a REST API for user management"},
      {"role": "assistant", "content": "Great choice! For a user management API, you will need..."}
    ]
  }'
```

---

## System Prompts

Customize AI behavior with system prompts:

### Code Reviewer
```json
{
  "systemPrompt": "You are an expert code reviewer. Focus on bugs, security issues, performance problems, and best practices violations. Be thorough but constructive."
}
```

### Security Expert
```json
{
  "systemPrompt": "You are a security expert. Analyze code for OWASP Top 10 vulnerabilities, injection attacks, authentication issues, and data exposure risks."
}
```

### Performance Optimizer
```json
{
  "systemPrompt": "You are a performance optimization expert. Identify bottlenecks, memory leaks, inefficient algorithms, and suggest improvements."
}
```

### Architecture Consultant
```json
{
  "systemPrompt": "You are a software architect. Provide advice on system design, patterns, scalability, and maintainability."
}
```

### Teacher
```json
{
  "systemPrompt": "You are a patient programming teacher. Explain concepts clearly with examples. Start with basics before advancing."
}
```

---

## Error Handling

### Invalid Request
```json
{
  "error": "Question is required"
}
```
**Solution:** Ensure `question` or `message` field is provided.

### API Key Missing
```json
{
  "error": "Claude API key not configured"
}
```
**Solution:** Set `ANTHROPIC_API_KEY` environment variable.

### Rate Limited
```json
{
  "error": "Rate limit exceeded"
}
```
**Solution:** Wait and retry, or upgrade API plan.

---

## Best Practices

### 1. Be Specific
❌ "Help with my code"
✅ "Why does this LINQ query throw an InvalidOperationException?"

### 2. Provide Context
❌ "Why doesn't this work?"
✅ "I'm using Entity Framework Core 8. Why does this query return null instead of an empty list?"

### 3. Include Error Messages
❌ "I get an error"
✅ "I get 'System.NullReferenceException: Object reference not set to an instance of an object' at line 42"

### 4. Share Relevant Code
Include the code you're asking about, properly formatted.

### 5. Use History for Complex Tasks
Build up context through conversation history for multi-step problems.

---

## PowerShell Helper Functions

Add these to your profile for quick access:

```powershell
function Ask-AI {
    param([string]$Question)
    $body = @{ question = $Question } | ConvertTo-Json
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/chat/ask" -Method Post -Body $body -ContentType "application/json"
    Write-Host $response.message
}

function Review-Code {
    param([string]$Code)
    $body = @{
        message = "Review this code for bugs and improvements:`n`n$Code"
        systemPrompt = "You are an expert code reviewer. Be thorough but constructive."
    } | ConvertTo-Json
    $response = Invoke-RestMethod -Uri "http://localhost:5000/api/chat/message" -Method Post -Body $body -ContentType "application/json"
    Write-Host $response.message
}

# Usage:
# Ask-AI "How do I use async/await?"
# Review-Code "public void Save(User u) { db.Users.Add(u); }"
```

---

## Token Usage

Each response includes `tokensUsed`:

```json
{
  "message": "...",
  "tokensUsed": 250
}
```

**Tips to reduce token usage:**
- Keep questions concise
- Avoid unnecessary history entries
- Use shorter system prompts
- Ask focused questions

---

## Rate Limits

The Claude API has rate limits. If you hit them:

1. Wait 60 seconds
2. Reduce request frequency
3. Use caching for repeated questions
4. Consider upgrading API plan
