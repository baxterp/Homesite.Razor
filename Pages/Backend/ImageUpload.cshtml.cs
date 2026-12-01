using ImageMagick;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace Homesite.Razor.Pages.Backend
{
    public class ImageUploadModel : PageModel
    {
        private const long CompressionThresholdBytes = 500 * 1024;
        private const long MaximumUploadBytes = 20 * 1024 * 1024;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ImageUploadModel> _logger;

        public ImageUploadModel(IWebHostEnvironment environment, ILogger<ImageUploadModel> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public string? UploadMessage { get; private set; }
        public string? UploadError { get; private set; }
        public IReadOnlyList<UserImageItem> UserImages { get; private set; } = [];

        public void OnGet()
        {
            LoadUserImages();
        }

        [RequestSizeLimit(MaximumUploadBytes)]
        public async Task<IActionResult> OnPostUploadAsync(IFormFile? imageFile)
        {
            if (imageFile is null || imageFile.Length == 0)
            {
                UploadError = "Choose an image file to upload.";
                return Page();
            }

            if (imageFile.Length > MaximumUploadBytes)
            {
                UploadError = "The image must be smaller than 20 MB.";
                return Page();
            }

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".webp")
            {
                UploadError = "Only JPG, PNG, and WEBP image files are supported.";
                return Page();
            }

            try
            {
                using var inputStream = imageFile.OpenReadStream();
                using var image = new MagickImage(inputStream);
                if (image.Format is not MagickFormat.Jpeg and not MagickFormat.Png and not MagickFormat.WebP)
                {
                    UploadError = "The uploaded file is not a supported image.";
                    return Page();
                }

                byte[]? optimizedImage = null;
                var outputExtension = GetFileExtension(image.Format);
                if (imageFile.Length > CompressionThresholdBytes)
                {
                    image.Strip();
                    image.Resize(new MagickGeometry("1920x1920>"));

                    for (var attempt = 0; attempt < 5; attempt++)
                    {
                        image.Quality = (uint)(80 - attempt * 10);
                        using var outputStream = new MemoryStream();
                        image.Write(outputStream, MagickFormat.WebP);
                        optimizedImage = outputStream.ToArray();

                        if (optimizedImage.Length <= CompressionThresholdBytes || attempt == 4)
                        {
                            break;
                        }

                        image.Resize(Math.Max(1u, image.Width * 4 / 5), Math.Max(1u, image.Height * 4 / 5));
                    }

                    outputExtension = ".webp";
                }

                var originalFileName = Path.GetFileNameWithoutExtension(imageFile.FileName);
                var safeFileName = string.Concat(originalFileName.Select(character =>
                    Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
                if (string.IsNullOrWhiteSpace(safeFileName))
                {
                    safeFileName = "image";
                }

                var fileName = $"{safeFileName}{outputExtension}";
                var uploadDirectory = Path.Combine(_environment.WebRootPath, "_frontend", "images", "userImages");
                Directory.CreateDirectory(uploadDirectory);
                var destinationPath = Path.Combine(uploadDirectory, fileName);
                var uniqueFileName = Path.GetFileNameWithoutExtension(fileName);
                var suffix = 1;
                while (System.IO.File.Exists(destinationPath))
                {
                    var candidateName = $"{uniqueFileName}-{suffix++}{outputExtension}";
                    destinationPath = Path.Combine(uploadDirectory, candidateName);
                    fileName = candidateName;
                }

                await using (var destination = new FileStream(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    if (optimizedImage is not null)
                    {
                        await destination.WriteAsync(optimizedImage);
                    }
                    else
                    {
                        inputStream.Position = 0;
                        await inputStream.CopyToAsync(destination);
                    }
                }

                UploadMessage = optimizedImage is null
                    ? $"Image uploaded as {fileName}."
                    : $"Image optimized and uploaded as {fileName}.";
                LoadUserImages();
                return Page();
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to upload image {FileName}.", imageFile.FileName);
                UploadError = "The image could not be uploaded. Ensure it is a valid JPG, PNG, or WEBP image.";
                LoadUserImages();
                return Page();
            }
        }

        public IActionResult OnPostDelete(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
            {
                UploadError = "The selected image name is invalid.";
                LoadUserImages();
                return Page();
            }

            var imagePath = Path.Combine(GetUploadDirectory(), fileName);
            if (!System.IO.File.Exists(imagePath))
            {
                UploadError = "The selected image could not be found.";
                LoadUserImages();
                return Page();
            }

            if (IsImageUsed(fileName))
            {
                UploadError = "This image is in use and cannot be deleted.";
                LoadUserImages();
                return Page();
            }

            try
            {
                System.IO.File.Delete(imagePath);
                UploadMessage = $"Image {fileName} was deleted.";
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to delete image {FileName}.", fileName);
                UploadError = "The image could not be deleted.";
            }

            LoadUserImages();
            return Page();
        }

        private void LoadUserImages()
        {
            var directory = GetUploadDirectory();
            if (!Directory.Exists(directory))
            {
                UserImages = [];
                return;
            }

            UserImages = Directory.EnumerateFiles(directory)
                .Where(path => IsSupportedImageExtension(Path.GetExtension(path)))
                .Select(path => new UserImageItem(
                    Path.GetFileName(path),
                    $"/_frontend/images/userImages/{Uri.EscapeDataString(Path.GetFileName(path))}",
                    IsImageUsed(Path.GetFileName(path))))
                .OrderBy(image => image.FileName, StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private bool IsImageUsed(string fileName)
        {
            var contentRoot = _environment.ContentRootPath;
            var searchableExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                ".cshtml", ".cs", ".css", ".js", ".json", ".html"
            };

            try
            {
                foreach (var file in Directory.EnumerateFiles(contentRoot, "*", SearchOption.AllDirectories))
                {
                    if (file.StartsWith(Path.Combine(contentRoot, "bin") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                        file.StartsWith(Path.Combine(contentRoot, "obj") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                        file.StartsWith(GetUploadDirectory() + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ||
                        !searchableExtensions.Contains(Path.GetExtension(file)))
                    {
                        continue;
                    }

                    using var reader = new StreamReader(file, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
                    if (reader.ReadToEnd().Contains(fileName, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Could not verify whether image {FileName} is in use.", fileName);
                return true;
            }

            return false;
        }

        private string GetUploadDirectory()
        {
            return Path.Combine(_environment.WebRootPath, "_frontend", "images", "userImages");
        }

        private static bool IsSupportedImageExtension(string? extension)
        {
            return extension is not null &&
                   (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".png", StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".webp", StringComparison.OrdinalIgnoreCase));
        }
        private static string GetFileExtension(MagickFormat format)
        {
            return format switch
            {
                MagickFormat.Jpeg => ".jpg",
                MagickFormat.Png => ".png",
                MagickFormat.WebP => ".webp",
                _ => throw new InvalidOperationException("Unsupported image format.")
            };
        }
    }

    public sealed record UserImageItem(string FileName, string Url, bool IsUsed);
}
