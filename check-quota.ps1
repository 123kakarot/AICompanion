# Check Gemini API Quota Status
$apiKey = "AIzaSyD3OwAucumMhWmVgcBI0OAdfT7TTG8bKtk"
$model = "gemini-2.0-flash"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Gemini API Quota Status" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$url = "https://generativelanguage.googleapis.com/v1beta/models/$model`:generateContent?key=$apiKey"

$body = @{
    contents = @(
        @{
            role = "user"
            parts = @(@{ text = "Hi" })
        }
    )
    generationConfig = @{
        maxOutputTokens = 10
    }
} | ConvertTo-Json -Depth 10

Write-Host "Testing API..." -ForegroundColor Yellow
Write-Host ""

try {
    $response = Invoke-RestMethod -Uri $url -Method Post -Body $body -ContentType "application/json" -TimeoutSec 10
    Write-Host "SUCCESS! API is working" -ForegroundColor Green
    Write-Host "Your quota is available." -ForegroundColor Green
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    Write-Host "FAILED - Status Code: $statusCode" -ForegroundColor Red
    Write-Host ""

    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        $reader.Close()

        try {
            $errorJson = $responseBody | ConvertFrom-Json
            Write-Host "Error Message:" -ForegroundColor Yellow
            Write-Host $errorJson.error.message
            Write-Host ""

            # Calculate time until reset
            $now = [DateTime]::UtcNow
            $midnightUtc = $now.Date.AddDays(1)
            $timeUntilReset = $midnightUtc - $now

            Write-Host "Current Time (UTC): $($now.ToString('HH:mm:ss'))" -ForegroundColor Cyan
            Write-Host "Quota Resets At: Midnight UTC (7 AM Vietnam)" -ForegroundColor Cyan
            Write-Host "Time Until Reset: $($timeUntilReset.Hours)h $($timeUntilReset.Minutes)m" -ForegroundColor Green
            Write-Host ""
            Write-Host "SOLUTIONS:" -ForegroundColor Magenta
            Write-Host "1. Wait $($timeUntilReset.Hours)h $($timeUntilReset.Minutes)m for reset" -ForegroundColor White
            Write-Host "2. Get new key: https://aistudio.google.com/app/apikey" -ForegroundColor White
            Write-Host "3. Check usage: https://ai.dev/usage" -ForegroundColor White
        } catch {
            Write-Host $responseBody
        }
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
