param(
    [Parameter(Mandatory = $true)]
    [ValidateScript({ Test-Path -LiteralPath $_ -PathType Leaf })]
    [string]$ExePath
)

$resolvedExe = (Resolve-Path -LiteralPath $ExePath).Path
$extensions = @(".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff")

$actions = @(
    @{ Key = "QuickImageRotate.Clockwise.Copy"; Label = "Rotate 90° clockwise (copy)"; Direction = "--clockwise"; Mode = "--copy" },
    @{ Key = "QuickImageRotate.Counterclockwise.Copy"; Label = "Rotate 90° counterclockwise (copy)"; Direction = "--counterclockwise"; Mode = "--copy" },
    @{ Key = "QuickImageRotate.Clockwise.Overwrite"; Label = "Rotate 90° clockwise (overwrite)"; Direction = "--clockwise"; Mode = "--overwrite" },
    @{ Key = "QuickImageRotate.Counterclockwise.Overwrite"; Label = "Rotate 90° counterclockwise (overwrite)"; Direction = "--counterclockwise"; Mode = "--overwrite" }
)

foreach ($extension in $extensions) {
    $menuRoot = "HKCU:\Software\Classes\SystemFileAssociations\$extension\shell"

    foreach ($action in $actions) {
        $actionKey = Join-Path $menuRoot $action.Key
        $commandKey = Join-Path $actionKey "command"

        New-Item -Path $commandKey -Force | Out-Null
        Set-ItemProperty -Path $actionKey -Name "MUIVerb" -Value $action.Label
        Set-Item -Path $commandKey -Value ('"{0}" {1} {2} "%1"' -f $resolvedExe, $action.Direction, $action.Mode)
    }
}

Write-Host "Quick Image Rotate context-menu entries installed for JPG, PNG, BMP and TIFF files."
Write-Host "Copy actions preserve the original. Overwrite actions ask for confirmation."
Write-Host "On Windows 11, check under 'Show more options' if they are not immediately visible."
