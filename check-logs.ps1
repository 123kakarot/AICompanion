$logFile = Get-ChildItem "C:\Users\Admin\source\PJ_2025\AICompanion\logs" -Filter "aicompanion-*.log" | Sort-Object LastWriteTime -Descending | Select-Object -First 1

if ($logFile) {
    Write-Output "=== Latest log file: $($logFile.Name) ==="
    Get-Content $logFile.FullName -Tail 30
} else {
    Write-Output "No log files found"
}
