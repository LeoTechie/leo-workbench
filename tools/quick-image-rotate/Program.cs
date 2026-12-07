using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace QuickImageRotate;

internal static class Program
{
    private static readonly HashSet<string> SupportedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff" };

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 2 ||
            (args[0] != "--clockwise" && args[0] != "--counterclockwise") ||
            !File.Exists(args[1]))
        {
            ShowMessage(
                "Quick Image Rotate was started with an invalid file or command.",
                "Quick Image Rotate",
                MessageBoxIcon.Warning);
            return 2;
        }

        string sourcePath = Path.GetFullPath(args[1]);
        string extension = Path.GetExtension(sourcePath);

        if (!SupportedExtensions.Contains(extension))
        {
            ShowMessage(
                $"This image format is not supported: {extension}",
                "Unsupported image",
                MessageBoxIcon.Warning);
            return 2;
        }

        try
        {
            RotateImage(sourcePath, args[0] == "--clockwise");
            return 0;
        }
        catch (Exception ex) when (ex is ExternalException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            ShowMessage(
                $"Could not rotate the image.\n\n{ex.Message}",
                "Quick Image Rotate",
                MessageBoxIcon.Error);
            return 1;
        }
        catch (Exception ex)
        {
            ShowMessage(
                $"An unexpected error occurred.\n\n{ex.Message}",
                "Quick Image Rotate",
                MessageBoxIcon.Error);
            return 1;
        }
    }

    private static void RotateImage(string sourcePath, bool clockwise)
    {
        string extension = Path.GetExtension(sourcePath);
        ImageFormat format = GetImageFormat(extension);
        string outputPath = GetAvailableOutputPath(sourcePath);

        // Clone the source so the original file is not locked while the output is written.
        using Image source = Image.FromFile(sourcePath);
        using Bitmap rotated = new(source.Width, source.Height, PixelFormat.Format32bppArgb);

        using (Graphics graphics = Graphics.FromImage(rotated))
        {
            graphics.Clear(Color.Transparent);
            graphics.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height));
        }

        rotated.RotateFlip(clockwise
            ? RotateFlipType.Rotate90FlipNone
            : RotateFlipType.Rotate270FlipNone);

        // Rotation swaps width and height, so save through a bitmap created from the rotated image.
        using Bitmap output = new(rotated);
        output.Save(outputPath, format);

        ShowMessage(
            $"Rotated image saved:\n{outputPath}",
            "Quick Image Rotate",
            MessageBoxIcon.Information);
    }

    private static string GetAvailableOutputPath(string sourcePath)
    {
        string directory = Path.GetDirectoryName(sourcePath)!;
        string name = Path.GetFileNameWithoutExtension(sourcePath);
        string extension = Path.GetExtension(sourcePath);

        string candidate = Path.Combine(directory, $"{name}_rotated{extension}");
        int number = 2;

        while (File.Exists(candidate))
        {
            candidate = Path.Combine(directory, $"{name}_rotated ({number}){extension}");
            number++;
        }

        return candidate;
    }

    private static ImageFormat GetImageFormat(string extension) =>
        extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => ImageFormat.Jpeg,
            ".png" => ImageFormat.Png,
            ".bmp" => ImageFormat.Bmp,
            ".tif" or ".tiff" => ImageFormat.Tiff,
            _ => throw new NotSupportedException($"Unsupported image format: {extension}")
        };

    private static void ShowMessage(string message, string title, MessageBoxIcon icon) =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
}
