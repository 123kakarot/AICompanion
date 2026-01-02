# Direct Database Test - Verify data can be loaded

Write-Host "=== Testing Database Load Directly ===" -ForegroundColor Cyan
Write-Host ""

# Test 1: Database connection
Write-Host "[1] Testing database connection..." -ForegroundColor Yellow
try {
    $result = sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT @@VERSION" -h -1 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Database connection successful" -ForegroundColor Green
    } else {
        Write-Host "❌ Database connection FAILED" -ForegroundColor Red
        Write-Host $result -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Error connecting to database: $_" -ForegroundColor Red
    exit 1
}

# Test 2: Task count
Write-Host ""
Write-Host "[2] Counting tasks..." -ForegroundColor Yellow
$taskCount = sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT COUNT(*) FROM Tasks WHERE IsDeleted = 0" -h -1 -W
Write-Host "✅ Found $taskCount tasks in database" -ForegroundColor Green

if ($taskCount -eq 0) {
    Write-Host "❌ No tasks in database! Need to seed data." -ForegroundColor Red
    exit 1
}

# Test 3: Show tasks with enum values
Write-Host ""
Write-Host "[3] Task details:" -ForegroundColor Yellow
Write-Host "ID | Title                        | Category | Priority | Status" -ForegroundColor Cyan
Write-Host "---|------------------------------|----------|----------|--------" -ForegroundColor Cyan
sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "
SELECT
    CAST(Id AS VARCHAR(3)) + ' | ' +
    LEFT(Title, 28) + ' | ' +
    CAST(Category AS VARCHAR(8)) + ' | ' +
    LEFT(Priority, 8) + ' | ' +
    LEFT(Status, 8) as TaskInfo
FROM Tasks
WHERE IsDeleted = 0
ORDER BY Id
" -h -1

# Test 4: Worker count
Write-Host ""
Write-Host "[4] Counting AI workers..." -ForegroundColor Yellow
$workerCount = sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "SELECT COUNT(*) FROM AiWorkers WHERE IsDeleted = 0" -h -1 -W
Write-Host "✅ Found $workerCount AI workers in database" -ForegroundColor Green

if ($workerCount -eq 0) {
    Write-Host "❌ No workers in database! Need to seed data." -ForegroundColor Red
    exit 1
}

# Test 5: Show workers
Write-Host ""
Write-Host "[5] AI Worker details:" -ForegroundColor Yellow
Write-Host "ID      | Name               | Skills" -ForegroundColor Cyan
Write-Host "--------|--------------------|---------------------------------" -ForegroundColor Cyan
sqlcmd -S "DESKTOP-VA9S9IU\SQLEXPRESS" -U sa -P "123456" -d aicompanion -Q "
SELECT TOP 5
    WorkerId + ' | ' +
    LEFT(ISNULL(Name, 'No name'), 18) + ' | ' +
    LEFT(ISNULL(Skills, 'No skills'), 30) as WorkerInfo
FROM AiWorkers
WHERE IsDeleted = 0
ORDER BY Id
" -h -1

Write-Host ""
Write-Host "=== Database Test Complete ===" -ForegroundColor Green
Write-Host ""
Write-Host "✅ Database has data and is accessible!" -ForegroundColor Green
Write-Host "✅ $taskCount tasks exist" -ForegroundColor Green
Write-Host "✅ $workerCount workers exist" -ForegroundColor Green
Write-Host ""
Write-Host "If the app UI is still empty, the problem is in the application code." -ForegroundColor Yellow
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Make sure you're running the LATEST built version" -ForegroundColor Yellow
Write-Host "2. Delete bin/ and obj/ folders and rebuild" -ForegroundColor Yellow
Write-Host "3. Check logs at: logs/aicompanion-$(Get-Date -Format 'yyyy-MM-dd').log" -ForegroundColor Yellow
