$menuRoot = "HKCU:\Software\Classes\SystemFileAssociations\image\shell"

Remove-Item -Path (Join-Path $menuRoot "QuickImageRotate.Clockwise") -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path (Join-Path $menuRoot "QuickImageRotate.Counterclockwise") -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "Quick Image Rotate context-menu entries removed for the current Windows user."
