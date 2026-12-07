param(
    [Parameter(Mandatory = $true)]
    [ValidateScript({ Test-Path -LiteralPath $_ -PathType Leaf })]
    [string]$ExePath
)

$resolvedExe = (Resolve-Path -LiteralPath $ExePath).Path
$menuRoot = "HKCU:\Software\Classes\SystemFileAssociations\image\shell"

$actions = @(
    @{
        Key = "QuickImageRotate.Clockwise"
        Label = "Rotate 90° clockwise"
        Argument = "--clockwise"
    },
    @{
        Key = "QuickImageRotate.Counterclockwise"
        Label = "Rotate 90° counterclockwise"
        Argument = "--counterclockwise"
    }
)

foreach ($action in $actions) {
    $commandKey = Join-Path (Join-Path $menuRoot $action.Key) "command"
    New-Item -Path $commandKey -Force | Out-Null
    Set-Item -Path (Join-Path (Join-Path $menuRoot $action.Key) "(default)") -Value $action.Label -ErrorAction SilentlyContinue
    Set-ItemProperty -Path (Join-Path $menuRoot $action.Key) -Name "MUIVerb" -Value $action.Label
    Set-ItemProperty -Path $commandKey -Name "(default)" -Value ('"{0}" {1} "%1"' -f $resolvedExe, $action.Argument)
}

Write-Host "Quick Image Rotate context-menu entries installed for the current Windows user."
Write-Host "On Windows 11, check under 'Show more options' if they are not immediately visible."
