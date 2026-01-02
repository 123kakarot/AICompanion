# Update hardcoded hex color backgrounds to MeshGradientBackground

$viewsPath = "src\AICompanion.App\Views"
$xamlFiles = Get-ChildItem -Path $viewsPath -Filter "*.xaml" -Recurse

$updatedCount = 0

foreach ($file in $xamlFiles) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content

    # Update hardcoded hex backgrounds (common light colors)
    $content = $content -replace 'Background="#F5F7FA"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="#FFFFFF"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="#F8FAFC"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="#F1F5F9"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="White"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="WhiteSmoke"', 'Background="{DynamicResource MeshGradientBackground}"'

    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        Write-Host "Updated: $($file.Name)"
        $updatedCount++
    }
}

Write-Host ""
Write-Host "Updated $updatedCount files with hardcoded backgrounds"
