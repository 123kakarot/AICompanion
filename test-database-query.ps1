# Quick diagnostic: Test if database query returns tasks

Write-Host "=== Database Diagnostic Test ===" -ForegroundColor Cyan

# Test 1: Check if database exists
Write-Host "`n[1] Checking database..." -ForegroundColor Yellow
$dbCheck = sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -Q "SELECT name FROM sys.databases WHERE name = 'aicompanion'" -C 2>&1

if ($dbCheck -match "aicompanion") {
    Write-Host "✅ Database 'aicompanion' exists" -ForegroundColor Green
} else {
    Write-Host "❌ Database 'aicompanion' NOT FOUND!" -ForegroundColor Red
    exit 1
}

# Test 2: Check task count
Write-Host "`n[2] Checking task count..." -ForegroundColor Yellow
$taskCount = sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT COUNT(*) as TaskCount FROM Tasks WHERE IsDeleted = 0" -C -h -1 -W

Write-Host "✅ Tasks in database: $taskCount" -ForegroundColor Green

# Test 3: Check worker count
Write-Host "`n[3] Checking AI worker count..." -ForegroundColor Yellow
$workerCount = sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT COUNT(*) as WorkerCount FROM AiWorkers WHERE IsDeleted = 0" -C -h -1 -W

Write-Host "✅ AI Workers in database: $workerCount" -ForegroundColor Green

# Test 4: Show actual task data
Write-Host "`n[4] Sample task data..." -ForegroundColor Yellow
sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT TOP 3 Id, Title, Category, Priority, Status FROM Tasks WHERE IsDeleted = 0" -C

# Test 5: Check column types
Write-Host "`n[5] Checking column data types..." -ForegroundColor Yellow
sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Tasks' AND COLUMN_NAME IN ('Category', 'Priority', 'Status', 'IsDeleted')" -C

Write-Host "`n=== Diagnostic Complete ===" -ForegroundColor Cyan
Write-Host "If tasks show above but UI is empty, the issue is in the application code." -ForegroundColor Yellow
Write-Host "Run the app and check logs at: logs/aicompanion-$(Get-Date -Format 'yyyy-MM-dd').log" -ForegroundColor Yellow
