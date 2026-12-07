using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace QuickImageRotate;

internal static class Program
{
    private static readonly HashSet<string> SupportedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff" };

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length != 3 ||
            (args[0] != "--clockwise" && args[0] != "--counterclockwise") ||
            (args[1] != "--copy" && args[1] != "--overwrite") ||
            !File.Exists(args[2]))
        {
            ShowMessage(
                "Quick Image Rotate was started with an invalid file or command.",
                "Quick Image Rotate",
                MessageBoxIcon.Warning);
            return 2;
        }

        string sourcePath = Path.GetFullPath(args[2]);
        string extension = Path.GetExtension(sourcePath);

        if (!SupportedExtensions.Contains(extension))
        {
            ShowMessage(
                $"This image format is not supported: {extension}",
                "Unsupported image",
                MessageBoxIcon.Warning);
            return 2;
        }

        bool clockwise = args[0] == "--clockwise";
        bool overwrite = args[1] == "--overwrite";

        if (overwrite)
        {
            DialogResult answer = MessageBox.Show(
                $"This will replace the original image:\n\n{sourcePath}\n\nDo you want to continue?",
                "Confirm overwrite",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
                return 0;
        }

        try
        {
            string savedPath = RotateImage(sourcePath, clockwise, overwrite);
            ShowMessage(
                overwrite ? $"Original image updated:\n{savedPath}" : $"Rotated copy saved:\n{savedPath}",
                "Quick Image Rotate",
                MessageBoxIcon.Information);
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

    private static string RotateImage(string sourcePath, bool clockwise, bool overwrite)
    {
        string extension = Path.GetExtension(sourcePath);
        ImageFormat format = GetImageFormat(extension);
        string outputPath = overwrite ? sourcePath : GetAvailableOutputPath(sourcePath);
        string temporaryPath = overwrite
            ? Path.Combine(Path.GetDirectoryName(sourcePath)!, $".{Guid.NewGuid():N}.tmp{extension}")
            : outputPath;

        try
        {
            using (Image source = Image.FromFile(sourcePath))
            using (Bitmap rotated = new(source))
            {
                rotated.RotateFlip(clockwise
                    ? RotateFlipType.Rotate90FlipNone
                    : RotateFlipType.Rotate270FlipNone);

                SaveImage(rotated, temporaryPath, format);
            }

            if (overwrite)
                File.Move(temporaryPath, sourcePath, overwrite: true);

            return outputPath;
        }
        finally
        {
            if (overwrite && File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private static void SaveImage(Bitmap image, string path, ImageFormat format)
    {
        // JPEG has no alpha channel. Render onto white to avoid encoder errors or black transparent areas.
        if (format.Guid == ImageFormat.Jpeg.Guid)
        {
            using Bitmap jpeg = new(image.Width, image.Height, PixelFormat.Format24bppRgb);
            using (Graphics graphics = Graphics.FromImage(jpeg))
            {
                graphics.Clear(Color.White);
                graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height));
            }

            jpeg.Save(path, ImageFormat.Jpeg);
            return;
        }

        image.Save(path, format);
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
