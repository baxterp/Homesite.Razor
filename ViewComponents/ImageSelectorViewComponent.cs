using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Homesite.Razor.ViewComponents
{
    public sealed class ImageSelectorViewComponent : ViewComponent
    {
        private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private readonly IWebHostEnvironment _environment;

        public ImageSelectorViewComponent(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public IViewComponentResult Invoke(string fieldName, string fieldId, string? currentValue)
        {
            var imageRoot = Path.Combine(_environment.WebRootPath, "_frontend", "images");
            var images = Directory.Exists(imageRoot)
                ? Directory.EnumerateFiles(imageRoot, "*", new EnumerationOptions
                    {
                        RecurseSubdirectories = true,
                        IgnoreInaccessible = true,
                        AttributesToSkip = FileAttributes.ReparsePoint
                    })
                    .Where(path => SupportedExtensions.Contains(Path.GetExtension(path)))
                    .Select(path =>
                    {
                        var relativePath = Path.GetRelativePath(imageRoot, path);
                        var url = "/_frontend/images/" + string.Join("/", relativePath
                            .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                            .Select(Uri.EscapeDataString));
                        return new ImageSelectorItem(url, relativePath.Replace(Path.DirectorySeparatorChar, '/'));
                    })
                    .OrderBy(image => image.DisplayName, StringComparer.OrdinalIgnoreCase)
                    .ToArray()
                : [];

            return View(new ImageSelectorViewModel(fieldName, fieldId, currentValue ?? string.Empty, images));
        }
    }

    public sealed record ImageSelectorItem(string Url, string DisplayName);

    public sealed record ImageSelectorViewModel(
        string FieldName,
        string FieldId,
        string CurrentValue,
        IReadOnlyList<ImageSelectorItem> Images);
}
