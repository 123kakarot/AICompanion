# Force clean rebuild and run with latest code

Write-Host "=== Forcing Fresh Build ===" -ForegroundColor Cyan
Write-Host ""

# Step 1: Kill any running instances
Write-Host "[1] Killing any running instances..." -ForegroundColor Yellow
Get-Process -Name "AICompanion*" -ErrorAction SilentlyContinue | Stop-Process -Force
Write-Host "✅ Processes stopped" -ForegroundColor Green

# Step 2: Delete all bin and obj folders
Write-Host ""
Write-Host "[2] Deleting cached build artifacts..." -ForegroundColor Yellow
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory | Remove-Item -Recurse -Force
Write-Host "✅ Cached builds deleted" -ForegroundColor Green

# Step 3: Clean solution
Write-Host ""
Write-Host "[3] Cleaning solution..." -ForegroundColor Yellow
dotnet clean AICompanion.sln --nologo
Write-Host "✅ Solution cleaned" -ForegroundColor Green

# Step 4: Rebuild
Write-Host ""
Write-Host "[4] Rebuilding solution..." -ForegroundColor Yellow
dotnet build AICompanion.sln --no-incremental --nologo
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed! Check errors above." -ForegroundColor Red
    exit 1
}
Write-Host "✅ Build successful" -ForegroundColor Green

# Step 5: Run the app
Write-Host ""
Write-Host "[5] Launching application..." -ForegroundColor Yellow
Write-Host "Watch for logs in: logs/aicompanion-$(Get-Date -Format 'yyyy-MM-dd').log" -ForegroundColor Cyan
Write-Host ""
Write-Host "=== APP STARTING ===" -ForegroundColor Green
Write-Host ""

dotnet run --project src/AICompanion.App/AICompanion.App.csproj
