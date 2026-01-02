# Update all Window backgrounds to use MeshGradientBackground

$viewsPath = "src\AICompanion.App\Views"
$xamlFiles = Get-ChildItem -Path $viewsPath -Filter "*.xaml" -Recurse

$updatedCount = 0
$skippedCount = 0

foreach ($file in $xamlFiles) {
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content

    # Update Window Background attributes
    $content = $content -replace 'Background="{DynamicResource BackgroundBrush}"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="{DynamicResource BackgroundSecondaryBrush}"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="{StaticResource BackgroundBrush}"', 'Background="{DynamicResource MeshGradientBackground}"'
    $content = $content -replace 'Background="{StaticResource BackgroundSecondaryBrush}"', 'Background="{DynamicResource MeshGradientBackground}"'

    # Check if content changed
    if ($content -ne $originalContent) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        Write-Host "Updated: $($file.Name)"
        $updatedCount++
    } else {
        Write-Host "Skipped: $($file.Name)"
        $skippedCount++
    }
}

Write-Host ""
Write-Host "Updated: $updatedCount files"
Write-Host "Skipped: $skippedCount files"
