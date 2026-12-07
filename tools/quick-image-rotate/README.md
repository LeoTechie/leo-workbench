# Quick Image Rotate

A lightweight Windows utility that adds image rotation actions to File Explorer:

- Rotate 90° clockwise (copy)
- Rotate 90° counterclockwise (copy)
- Rotate 90° clockwise (overwrite)
- Rotate 90° counterclockwise (overwrite)

## MVP behaviour

- Supported formats: JPG/JPEG, PNG, BMP and TIFF.
- Copy mode creates a new file beside the original, using the suffix `_rotated`.
- If that filename already exists, a numbered suffix is added instead of overwriting it.
- Overwrite mode asks for confirmation, writes to a temporary file, then replaces the original.
- JPEG output is rendered against a white background because JPEG does not support transparency.

## Build

Requires the .NET 10 SDK on Windows.

```powershell
dotnet build .\QuickImageRotate.csproj -c Release
```

For a self-contained Windows x64 executable (no separate .NET runtime installation required):

```powershell
dotnet publish .\QuickImageRotate.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The GitHub Actions workflow also publishes a self-contained Windows x64 build as an artifact named `quick-image-rotate-win-x64`.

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

- Multi-page TIFF handling and metadata preservation need dedicated testing.
- The context menu is registered per Windows user.
- Windows 11 may place classic registry-based menu entries under **Show more options**.
