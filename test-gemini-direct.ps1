# Direct test of Gemini API
$apiKey = "AIzaSyD3OwAucumMhWmVgcBI0OAdfT7TTG8bKtk"
$model = "gemini-2.0-flash"
$url = "https://generativelanguage.googleapis.com/v1beta/models/$model`:generateContent?key=$apiKey"

$body = @{
    contents = @(
        @{
            role = "user"
            parts = @(
                @{
                    text = "Say 'Hello' in one word"
                }
            )
        }
    )
    generationConfig = @{
        temperature = 0.7
        maxOutputTokens = 100
    }
} | ConvertTo-Json -Depth 10

Write-Host "Testing Gemini API..."
Write-Host "URL: $url"
Write-Host "Request body: $body"
Write-Host ""

try {
    $response = Invoke-RestMethod -Uri $url -Method Post -Body $body -ContentType "application/json" -TimeoutSec 30
    Write-Host "✅ SUCCESS!" -ForegroundColor Green
    Write-Host "Response:" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 10
} catch {
    Write-Host "❌ FAILED!" -ForegroundColor Red
    Write-Host "Status Code: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Red
    Write-Host "Error Message: $($_.Exception.Message)" -ForegroundColor Red

    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response Body: $responseBody" -ForegroundColor Red
    }
}
