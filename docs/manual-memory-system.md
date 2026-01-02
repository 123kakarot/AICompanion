# AICompanion Memory System - User Manual

The Memory System enables AICompanion to learn from your interactions, remember problems you've solved, and provide relevant context for future tasks.

---

## Overview

The Memory System stores three types of information:

| Type | Purpose | Example |
|------|---------|---------|
| **Problem** | Issues encountered | "Database timeout under load" |
| **Solution** | How problems were solved | "Increased connection pool size" |
| **Insight** | General learnings | "Always use connection pooling" |

---

## Quick Start

```bash
# Record a problem
curl -X POST http://localhost:5000/api/memory/problem \
  -H "Content-Type: application/json" \
  -d '{"title": "API returns 500", "description": "User endpoint fails randomly"}'

# Search memory
curl "http://localhost:5000/api/memory/search?query=API%20error"
```

---

## Endpoints

### POST /api/memory/problem

Record a problem you encountered.

**Request:**
```json
{
  "title": "Database connection timeout in production",
  "description": "SQL Server connections time out after 30 seconds under heavy load. Happens during peak hours (10am-2pm).",
  "context": {
    "environment": "production",
    "database": "SqlServer",
    "errorCode": "ETIMEDOUT",
    "frequency": "daily",
    "affectedUsers": 150
  }
}
```

**Response:**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
}
```

**Best Practices:**
- Use descriptive titles
- Include error messages in description
- Add relevant context (environment, version, etc.)

---

### POST /api/memory/solution

Record how you solved a problem.

**Request:**
```json
{
  "problemId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "solution": "1. Increased connection pool size from 100 to 200 in appsettings.json\n2. Added retry logic with exponential backoff\n3. Enabled connection pooling in connection string\n4. Added circuit breaker pattern for database calls\n\nConnection string change:\nPooling=true;Max Pool Size=200;Connection Timeout=60"
}
```

**Response:**
```json
{
  "id": "b2c3d4e5-f6a7-8901-bcde-f23456789012"
}
```

**Best Practices:**
- Be specific about what you changed
- Include code snippets or config changes
- Explain why the solution works

---

### POST /api/memory/insight

Record general learnings or best practices.

**Request:**
```json
{
  "title": "Always configure connection pooling for production databases",
  "insight": "Default connection pool size (100) is often too small for production workloads. Signs you need to increase it:\n- Intermittent connection timeouts\n- \"Max pool size reached\" errors\n- Slow response times under load\n\nRecommended settings:\n- Pool Size: 150-300 for most apps\n- Connection Timeout: 30-60 seconds\n- Always enable Pooling=true",
  "tags": ["database", "performance", "production", "sql-server"]
}
```

**Response:**
```json
{
  "id": "c3d4e5f6-a7b8-9012-cdef-345678901234"
}
```

**Best Practices:**
- Write insights as advice for your future self
- Include specific recommendations
- Use tags for categorization

---

### GET /api/memory/search

Search across all memory entries.

**Request:**
```
GET /api/memory/search?query=database%20connection&limit=10
```

**Response:**
```json
[
  {
    "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "type": "Problem",
    "title": "Database connection timeout in production",
    "content": "SQL Server connections time out after 30 seconds...",
    "context": {
      "environment": "production",
      "database": "SqlServer"
    },
    "importanceScore": 0.7,
    "createdAt": "2025-12-19T10:30:00Z",
    "tags": []
  },
  {
    "id": "c3d4e5f6-a7b8-9012-cdef-345678901234",
    "type": "Insight",
    "title": "Always configure connection pooling for production databases",
    "content": "Default connection pool size (100) is often too small...",
    "importanceScore": 0.6,
    "createdAt": "2025-12-19T11:00:00Z",
    "tags": ["database", "performance"]
  }
]
```

---

### GET /api/memory/context

Get relevant memories for a current task. Useful for providing context to AI.

**Request:**
```
GET /api/memory/context?task=optimize%20database%20queries&limit=5
```

**Response:**
```json
[
  {
    "id": "...",
    "type": "Solution",
    "title": "Solution for database timeout",
    "content": "Increased connection pool size...",
    "importanceScore": 0.8
  }
]
```

**Use Case:** Before asking AI for help, fetch relevant memories and include them in the prompt.

---

### GET /api/memory/summary/{date}

Get a summary of activities for a specific date.

**Request:**
```
GET /api/memory/summary/2025-12-19
```

**Response:**
```json
{
  "id": "...",
  "date": "2025-12-19",
  "problemsSolved": 3,
  "conversationsCount": 15,
  "keyLearnings": [
    "Connection pooling configuration",
    "Async/await best practices",
    "Entity Framework optimization"
  ],
  "summary": "Solved 3 problems, gained 5 insights."
}
```

---

### GET /api/memory/insights

Get recent insights from the last N days.

**Request:**
```
GET /api/memory/insights?days=7
```

**Response:**
```json
[
  "Always configure connection pooling for production databases",
  "Use async/await consistently through the call stack",
  "Prefer IAsyncEnumerable for streaming large datasets"
]
```

---

### GET /api/memory/{id}

Get a specific memory entry by ID.

**Request:**
```
GET /api/memory/a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

---

## Workflow Examples

### Workflow 1: Debug → Record → Learn

```bash
# 1. You encounter an error. Search for similar issues first:
curl "http://localhost:5000/api/memory/search?query=NullReferenceException"

# 2. If no relevant memory found, ask AI for help:
curl -X POST http://localhost:5000/api/chat/ask \
  -d '{"question": "How do I fix NullReferenceException when accessing nested objects?"}'

# 3. Record the problem:
curl -X POST http://localhost:5000/api/memory/problem \
  -d '{
    "title": "NullReferenceException accessing user.Profile.Name",
    "description": "User profile can be null when user hasnt completed setup"
  }'

# 4. Record the solution once you fix it:
curl -X POST http://localhost:5000/api/memory/solution \
  -d '{
    "problemId": "returned-id",
    "solution": "Used null-conditional operator: user?.Profile?.Name ?? \"Unknown\""
  }'

# 5. Record any insight:
curl -X POST http://localhost:5000/api/memory/insight \
  -d '{
    "title": "Always check for null in object chains",
    "insight": "Use ?. operator for nested object access to prevent NRE",
    "tags": ["csharp", "null-safety"]
  }'
```

### Workflow 2: Start Task with Context

```bash
# 1. Starting a new task? Get relevant context:
curl "http://localhost:5000/api/memory/context?task=implement%20caching"

# 2. Include context in AI request:
curl -X POST http://localhost:5000/api/chat/message \
  -d '{
    "message": "I need to implement caching for API responses",
    "systemPrompt": "You are helping with a C# project. Previous learnings: [paste context here]"
  }'
```

### Workflow 3: Daily Review

```bash
# Get today's summary:
curl "http://localhost:5000/api/memory/summary/2025-12-19"

# Get this week's insights:
curl "http://localhost:5000/api/memory/insights?days=7"
```

---

## Context Object

The `context` field accepts any JSON object. Useful for categorization:

```json
{
  "context": {
    "project": "MyApp",
    "environment": "production",
    "technology": "C#",
    "version": "8.0",
    "severity": "high",
    "component": "database",
    "errorCode": "SQL1234",
    "stackTrace": "at MyApp.Services.UserService...",
    "affectedFiles": ["UserService.cs", "DbContext.cs"]
  }
}
```

---

## Tags

Use tags to categorize insights:

```json
{
  "tags": [
    "csharp",
    "performance",
    "database",
    "async",
    "best-practice"
  ]
}
```

**Suggested Tag Categories:**
- **Technology:** csharp, typescript, python, sql
- **Domain:** database, api, ui, security
- **Type:** bug-fix, performance, refactor, pattern
- **Severity:** critical, important, minor
- **Environment:** development, staging, production

---

## Importance Score

Each memory has an importance score (0.0 to 1.0):

| Score | Meaning |
|-------|---------|
| 0.0 - 0.3 | Low importance |
| 0.4 - 0.6 | Normal importance |
| 0.7 - 0.8 | High importance |
| 0.9 - 1.0 | Critical |

**Default Scores:**
- Problem: 0.7
- Solution: 0.8
- Insight: 0.6

Memories with higher scores appear first in search results.

---

## PowerShell Helpers

```powershell
function Save-Problem {
    param(
        [string]$Title,
        [string]$Description
    )
    $body = @{
        title = $Title
        description = $Description
    } | ConvertTo-Json
    $result = Invoke-RestMethod -Uri "http://localhost:5000/api/memory/problem" -Method Post -Body $body -ContentType "application/json"
    Write-Host "Problem saved with ID: $($result.id)"
    return $result.id
}

function Save-Solution {
    param(
        [string]$ProblemId,
        [string]$Solution
    )
    $body = @{
        problemId = $ProblemId
        solution = $Solution
    } | ConvertTo-Json
    Invoke-RestMethod -Uri "http://localhost:5000/api/memory/solution" -Method Post -Body $body -ContentType "application/json"
}

function Search-Memory {
    param([string]$Query)
    Invoke-RestMethod "http://localhost:5000/api/memory/search?query=$Query"
}

# Usage:
# $problemId = Save-Problem "API error" "Getting 500 errors on POST requests"
# Save-Solution $problemId "Added validation for request body"
# Search-Memory "API error"
```

---

## Best Practices

### 1. Record While It's Fresh
Document problems and solutions immediately after resolving them.

### 2. Be Specific
❌ "Fixed the bug"
✅ "Fixed NullReferenceException in UserService.GetProfile() by adding null check"

### 3. Include Code Snippets
```json
{
  "solution": "Added null check:\n\n```csharp\nif (user?.Profile != null)\n{\n    return user.Profile.Name;\n}\n```"
}
```

### 4. Use Consistent Tags
Develop a tagging system and stick to it.

### 5. Review Regularly
Check weekly insights to reinforce learnings.

### 6. Search Before Asking
Always search memory before asking AI for help.

---

## Data Persistence

**Current Implementation:** In-memory storage (cleared on restart)

**For Production:** Configure database-backed storage in `appsettings.json`:
```json
{
  "Memory": {
    "Provider": "PostgreSQL",
    "ConnectionString": "..."
  }
}
```

---

## Privacy Note

All memory entries are stored locally. Nothing is sent to external services except when:
1. You explicitly ask AI about a topic
2. You use the context endpoint with AI

You control what information is shared with AI.
