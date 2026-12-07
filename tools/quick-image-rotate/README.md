# Quick Image Rotate

A lightweight Windows utility that adds two image rotation actions to File Explorer:

- Rotate 90° clockwise
- Rotate 90° counterclockwise

## MVP behaviour

- Supported formats: JPG/JPEG, PNG, BMP and TIFF.
- Default action creates a new file beside the original, using the suffix `_rotated`.
- If that filename already exists, a numbered suffix is added instead of overwriting it.
- Overwrite mode asks for confirmation before replacing the original.
- The original is left untouched in the default copy mode.

## Current implementation

The first implementation is a small .NET Windows application using the Windows GDI+ imaging APIs through `System.Drawing`. It is launched by File Explorer through per-user registry entries.

## Build

Requires the .NET 10 SDK on Windows.

```powershell
dotnet build .\QuickImageRotate.csproj -c Release
```

The executable will be produced under `bin\Release\net10.0-windows\`.

## Install the File Explorer menu

Run PowerShell as your normal Windows user (administrator rights are not required):

```powershell
.\scripts\Install-ContextMenu.ps1 -ExePath "C:\full\path\to\QuickImageRotate.exe"
```

Then right-click a supported image file. On Windows 11, the entries may appear under **Show more options**.

To remove the menu entries:

```powershell
.\scripts\Uninstall-ContextMenu.ps1
```

## Known MVP limitations

- This is an initial implementation; multi-page TIFF handling and metadata preservation need dedicated testing.
- The context menu is registered per Windows user.
- Windows 11 may place classic registry-based menu entries under **Show more options**.
