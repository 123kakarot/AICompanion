# Test Gemini API with different models
$apiKey = "AIzaSyD3OwAucumMhWmVgcBI0OAdfT7TTG8bKtk"
$models = @(
    "gemini-2.0-flash-exp",
    "gemini-2.0-flash",
    "gemini-1.5-flash",
    "gemini-1.5-pro",
    "gemini-pro"
)

$apiVersions = @("v1beta", "v1")

Write-Host "Testing Gemini API models..." -ForegroundColor Cyan
Write-Host ""

foreach ($version in $apiVersions) {
    Write-Host "=== Testing API Version: $version ===" -ForegroundColor Yellow

    foreach ($model in $models) {
        Write-Host "Testing model: $model" -ForegroundColor White

        $url = "https://generativelanguage.googleapis.com/$version/models/${model}:generateContent?key=$apiKey"

        $body = @{
            contents = @(
                @{
                    role = "user"
                    parts = @(
                        @{
                            text = "Say hello"
                        }
                    )
                }
            )
        } | ConvertTo-Json -Depth 10

        try {
            $response = Invoke-RestMethod -Uri $url -Method Post -Body $body -ContentType "application/json" -ErrorAction Stop

            $text = $response.candidates[0].content.parts[0].text
            Write-Host "  SUCCESS! Response: $text" -ForegroundColor Green
            Write-Host "  Working model: $model with API version: $version" -ForegroundColor Green
            Write-Host ""
        }
        catch {
            $errorMsg = $_.Exception.Message
            if ($_.Exception.Response) {
                $statusCode = $_.Exception.Response.StatusCode.value__
                Write-Host "  FAILED ($statusCode): $errorMsg" -ForegroundColor Red
            }
            else {
                Write-Host "  FAILED: $errorMsg" -ForegroundColor Red
            }
        }
    }
    Write-Host ""
}

Write-Host "Test complete!" -ForegroundColor Cyan
