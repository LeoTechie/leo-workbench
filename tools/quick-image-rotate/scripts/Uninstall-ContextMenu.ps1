$extensions = @(".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff")
$keys = @(
    "QuickImageRotate.Clockwise.Copy",
    "QuickImageRotate.Counterclockwise.Copy",
    "QuickImageRotate.Clockwise.Overwrite",
    "QuickImageRotate.Counterclockwise.Overwrite",
    "QuickImageRotate.Clockwise",
    "QuickImageRotate.Counterclockwise"
)

foreach ($extension in $extensions) {
    $menuRoot = "HKCU:\Software\Classes\SystemFileAssociations\$extension\shell"

    foreach ($key in $keys) {
        Remove-Item -Path (Join-Path $menuRoot $key) -Recurse -Force -ErrorAction SilentlyContinue
    }
}

# Clean up the earlier generic perceived-type registration if it exists.
$legacyRoot = "HKCU:\Software\Classes\SystemFileAssociations\image\shell"
Remove-Item -Path (Join-Path $legacyRoot "QuickImageRotate.Clockwise") -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path (Join-Path $legacyRoot "QuickImageRotate.Counterclockwise") -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Quick Image Rotate context-menu entries removed for the current Windows user."
