$menuRoot = "HKCU:\Software\Classes\SystemFileAssociations\image\shell"

$keys = @(
    "QuickImageRotate.Clockwise",
    "QuickImageRotate.Counterclockwise",
    "QuickImageRotate.Clockwise.Copy",
    "QuickImageRotate.Counterclockwise.Copy",
    "QuickImageRotate.Clockwise.Overwrite",
    "QuickImageRotate.Counterclockwise.Overwrite"
)

foreach ($key in $keys) {
    Remove-Item -Path (Join-Path $menuRoot $key) -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "Quick Image Rotate context-menu entries removed for the current Windows user."
