# AICompanion API Feature Test Script
# Run this after starting the API with: dotnet run --project src/AICompanion.API

$baseUrl = "http://localhost:5000"

Write-Host "===== AICompanion API Feature Tests =====" -ForegroundColor Cyan
Write-Host ""

# Test 1: Health Check
Write-Host "1. Testing Health Check..." -ForegroundColor Yellow
try {
    $health = Invoke-RestMethod -Uri "$baseUrl/health" -Method Get
    Write-Host "   Status: $($health.status)" -ForegroundColor Green
} catch {
    Write-Host "   ERROR: API not running. Start with: dotnet run --project src/AICompanion.API" -ForegroundColor Red
    exit 1
}

# Test 2: Simple Question
Write-Host ""
Write-Host "2. Testing Chat - Simple Question..." -ForegroundColor Yellow
$question = @{
    question = "What is dependency injection in 2 sentences?"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/chat/ask" -Method Post -Body $question -ContentType "application/json"
    Write-Host "   Response: $($response.message.Substring(0, [Math]::Min(200, $response.message.Length)))..." -ForegroundColor Green
    Write-Host "   Tokens: $($response.tokensUsed)" -ForegroundColor Gray
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "   Make sure ANTHROPIC_API_KEY is set" -ForegroundColor Yellow
}

# Test 3: Code Analysis - Read File
Write-Host ""
Write-Host "3. Testing Code Analysis - Read File..." -ForegroundColor Yellow
$testFile = "$PSScriptRoot\..\src\AICompanion.Core\Interfaces\IAIService.cs"
$encodedPath = [System.Uri]::EscapeDataString((Resolve-Path $testFile).Path)

try {
    $fileContent = Invoke-RestMethod -Uri "$baseUrl/api/code/read?path=$encodedPath" -Method Get
    Write-Host "   File: $($fileContent.path)" -ForegroundColor Green
    Write-Host "   Language: $($fileContent.language)" -ForegroundColor Green
    Write-Host "   Lines: $($fileContent.lineCount)" -ForegroundColor Green
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 4: Code Analysis - Glob Files
Write-Host ""
Write-Host "4. Testing Code Analysis - Find C# Files..." -ForegroundColor Yellow
$basePath = [System.Uri]::EscapeDataString((Resolve-Path "$PSScriptRoot\..\src\AICompanion.Core").Path)

try {
    $files = Invoke-RestMethod -Uri "$baseUrl/api/code/glob?pattern=**/*.cs&basePath=$basePath" -Method Get
    Write-Host "   Found $($files.Count) C# files in Core project" -ForegroundColor Green
    $files | Select-Object -First 5 | ForEach-Object { Write-Host "   - $(Split-Path $_ -Leaf)" -ForegroundColor Gray }
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 5: Code Analysis - Search Content
Write-Host ""
Write-Host "5. Testing Code Analysis - Search for 'interface'..." -ForegroundColor Yellow
$search = @{
    pattern = "public interface"
    filePattern = "**/*.cs"
    maxResults = 5
} | ConvertTo-Json

try {
    $results = Invoke-RestMethod -Uri "$baseUrl/api/code/search" -Method Post -Body $search -ContentType "application/json"
    Write-Host "   Found $($results.Count) matches" -ForegroundColor Green
    $results | ForEach-Object { Write-Host "   - $($_.filePath):$($_.lineNumber)" -ForegroundColor Gray }
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 6: Memory - Record Problem
Write-Host ""
Write-Host "6. Testing Memory - Record a Problem..." -ForegroundColor Yellow
$problem = @{
    title = "Test problem from script"
    description = "This is a test problem recorded via the API"
    context = @{
        source = "test-script"
        timestamp = (Get-Date).ToString("o")
    }
} | ConvertTo-Json

try {
    $problemResult = Invoke-RestMethod -Uri "$baseUrl/api/memory/problem" -Method Post -Body $problem -ContentType "application/json"
    Write-Host "   Problem ID: $($problemResult.id)" -ForegroundColor Green
    $problemId = $problemResult.id
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
    $problemId = $null
}

# Test 7: Memory - Record Solution
if ($problemId) {
    Write-Host ""
    Write-Host "7. Testing Memory - Record Solution..." -ForegroundColor Yellow
    $solution = @{
        problemId = $problemId
        solution = "The solution was to run the test script successfully!"
    } | ConvertTo-Json

    try {
        $solutionResult = Invoke-RestMethod -Uri "$baseUrl/api/memory/solution" -Method Post -Body $solution -ContentType "application/json"
        Write-Host "   Solution ID: $($solutionResult.id)" -ForegroundColor Green
    } catch {
        Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Test 8: Memory - Search
Write-Host ""
Write-Host "8. Testing Memory - Search..." -ForegroundColor Yellow
try {
    $memoryResults = Invoke-RestMethod -Uri "$baseUrl/api/memory/search?query=test&limit=5" -Method Get
    Write-Host "   Found $($memoryResults.Count) memory entries" -ForegroundColor Green
    $memoryResults | ForEach-Object { Write-Host "   - [$($_.type)] $($_.title)" -ForegroundColor Gray }
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 9: Project Analysis
Write-Host ""
Write-Host "9. Testing Project Analysis..." -ForegroundColor Yellow
$projectPath = [System.Uri]::EscapeDataString((Resolve-Path "$PSScriptRoot\..\src\AICompanion.Core").Path)

try {
    $project = Invoke-RestMethod -Uri "$baseUrl/api/code/project?path=$projectPath" -Method Get
    Write-Host "   Project Type: $($project.projectType)" -ForegroundColor Green
    Write-Host "   Languages: $($project.languages -join ', ')" -ForegroundColor Green
    Write-Host "   Total Lines: $($project.totalLines)" -ForegroundColor Green
    Write-Host "   Files: $($project.files.Count)" -ForegroundColor Green
} catch {
    Write-Host "   ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "===== Tests Complete =====" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Open Swagger UI: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  2. Read the full guide: docs/user-guide-api-features.md" -ForegroundColor White
Write-Host "  3. Try real-time chat with SignalR" -ForegroundColor White
