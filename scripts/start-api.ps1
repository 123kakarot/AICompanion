# Start AICompanion API Server
# Usage: .\scripts\start-api.ps1

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptDir

Write-Host "Starting AICompanion API..." -ForegroundColor Cyan

# Check for API key
if (-not $env:ANTHROPIC_API_KEY) {
    Write-Host "WARNING: ANTHROPIC_API_KEY not set. Chat features will fail." -ForegroundColor Yellow
    Write-Host "Set it with: `$env:ANTHROPIC_API_KEY = 'your-key'" -ForegroundColor Yellow
    Write-Host ""
}

Write-Host "API will be available at:" -ForegroundColor Green
Write-Host "  - REST API: http://localhost:5000/api" -ForegroundColor White
Write-Host "  - Swagger:  http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  - Chat Hub: http://localhost:5000/hubs/chat" -ForegroundColor White
Write-Host "  - Code Hub: http://localhost:5000/hubs/code" -ForegroundColor White
Write-Host ""

Set-Location $projectRoot
dotnet run --project src/AICompanion.API
