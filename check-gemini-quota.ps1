# Check Gemini API Quota Status
$apiKey = "AIzaSyD3OwAucumMhWmVgcBI0OAdfT7TTG8bKtk"
$model = "gemini-2.0-flash"

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "   Gemini API Quota Status Checker" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

# Test with minimal request to check quota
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

Write-Host "Testing API Key: $($apiKey.Substring(0,10))..." -ForegroundColor Yellow
Write-Host "Model: $model" -ForegroundColor Yellow
Write-Host ""

try {
    $response = Invoke-RestMethod -Uri $url -Method Post -Body $body -ContentType "application/json" -TimeoutSec 10

    Write-Host "✅ SUCCESS! API is working" -ForegroundColor Green
    Write-Host ""
    Write-Host "Response:" -ForegroundColor Green
    $response.candidates[0].content.parts[0].text
    Write-Host ""
    Write-Host "Your quota is NOT exhausted. API is working fine!" -ForegroundColor Green

} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__

    Write-Host "❌ API Request Failed" -ForegroundColor Red
    Write-Host "Status Code: $statusCode" -ForegroundColor Red
    Write-Host ""

    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        $reader.Close()

        try {
            $errorJson = $responseBody | ConvertFrom-Json
            $errorDetails = $errorJson.error

            Write-Host "Error Code: $($errorDetails.code)" -ForegroundColor Red
            Write-Host "Status: $($errorDetails.status)" -ForegroundColor Red
            Write-Host ""
            Write-Host "Message:" -ForegroundColor Yellow
            Write-Host $errorDetails.message -ForegroundColor Yellow
            Write-Host ""

            # Parse quota violations
            if ($errorDetails.details) {
                foreach ($detail in $errorDetails.details) {
                    if ($detail.'@type' -eq 'type.googleapis.com/google.rpc.QuotaFailure') {
                        Write-Host "📊 QUOTA VIOLATIONS:" -ForegroundColor Magenta
                        Write-Host ""
                        foreach ($violation in $detail.violations) {
                            Write-Host "  Metric: $($violation.quotaMetric)" -ForegroundColor White
                            Write-Host "  Quota ID: $($violation.quotaId)" -ForegroundColor White

                            if ($violation.quotaDimensions) {
                                Write-Host "  Location: $($violation.quotaDimensions.location)" -ForegroundColor Gray
                                Write-Host "  Model: $($violation.quotaDimensions.model)" -ForegroundColor Gray
                            }
                            Write-Host ""
                        }
                    }

                    if ($detail.'@type' -eq 'type.googleapis.com/google.rpc.RetryInfo') {
                        $retryDelay = $detail.retryDelay
                        Write-Host "⏱️  Retry After: $retryDelay" -ForegroundColor Cyan
                        Write-Host ""
                    }
                }
            }

            # Provide actionable advice
            Write-Host "============================================" -ForegroundColor Cyan
            Write-Host "   WHAT THIS MEANS:" -ForegroundColor Cyan
            Write-Host "============================================" -ForegroundColor Cyan
            Write-Host ""

            if ($errorDetails.status -eq "RESOURCE_EXHAUSTED") {
                Write-Host "Your Gemini API key has EXCEEDED its quota." -ForegroundColor Red
                Write-Host ""
                Write-Host "Gemini Free Tier Limits:" -ForegroundColor Yellow
                Write-Host "  • 15 requests per minute (RPM)" -ForegroundColor White
                Write-Host "  • 1,500 requests per day (RPD)" -ForegroundColor White
                Write-Host "  • 1 million tokens per minute" -ForegroundColor White
                Write-Host "  • 2 million tokens per day" -ForegroundColor White
                Write-Host ""
                Write-Host "Quota resets at: Midnight UTC" -ForegroundColor Cyan
                Write-Host "Your timezone (UTC+7): 7:00 AM daily" -ForegroundColor Cyan
                Write-Host ""

                # Calculate time until midnight UTC
                $now = [DateTime]::UtcNow
                $midnightUtc = $now.Date.AddDays(1)
                $timeUntilReset = $midnightUtc - $now

                Write-Host "Current UTC Time: $($now.ToString('yyyy-MM-dd HH:mm:ss')) UTC" -ForegroundColor Yellow
                Write-Host "Next Reset: $($midnightUtc.ToString('yyyy-MM-dd HH:mm:ss')) UTC" -ForegroundColor Yellow
                Write-Host "Time Until Reset: $($timeUntilReset.Hours)h $($timeUntilReset.Minutes)m" -ForegroundColor Green
                Write-Host ""

                Write-Host "OPTIONS:" -ForegroundColor Magenta
                Write-Host "  1. Wait $($timeUntilReset.Hours)h $($timeUntilReset.Minutes)m for quota reset" -ForegroundColor White
                Write-Host "  2. Get a new API key: https://aistudio.google.com/app/apikey" -ForegroundColor White
                Write-Host "  3. Check usage: https://ai.dev/usage?tab=rate-limit" -ForegroundColor White
                Write-Host ""
            }

        } catch {
            Write-Host "Raw Error Response:" -ForegroundColor Red
            Write-Host $responseBody -ForegroundColor Red
        }
    }
}

Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Check your usage dashboard:" -ForegroundColor Yellow
Write-Host "https://ai.dev/usage?tab=rate-limit" -ForegroundColor Cyan
Write-Host ""
Write-Host "Get a new API key (recommended):" -ForegroundColor Yellow
Write-Host "https://aistudio.google.com/app/apikey" -ForegroundColor Cyan
Write-Host ""
