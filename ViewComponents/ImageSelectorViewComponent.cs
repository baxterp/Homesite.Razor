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
            var rootFolder = Directory.Exists(imageRoot)
                ? BuildFolder(imageRoot, imageRoot)
                : new ImageSelectorFolder(string.Empty, string.Empty, [], []);

            return View(new ImageSelectorViewModel(fieldName, fieldId, currentValue ?? string.Empty, rootFolder));
        }

        private static ImageSelectorFolder BuildFolder(string imageRoot, string directory)
        {
            var folders = Directory.EnumerateDirectories(directory, "*", new EnumerationOptions
                {
                    IgnoreInaccessible = true,
                    AttributesToSkip = FileAttributes.ReparsePoint
                })
                .Select(path => BuildFolder(imageRoot, path))
                .OrderBy(folder => folder.Name, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var images = Directory.EnumerateFiles(directory, "*", new EnumerationOptions
                    {
                        IgnoreInaccessible = true,
                        AttributesToSkip = FileAttributes.ReparsePoint
                    })
                    .Where(path => SupportedExtensions.Contains(Path.GetExtension(path)))
                    .Select(path =>
                    {
                        var relativePath = Path.GetRelativePath(imageRoot, path).Replace(Path.DirectorySeparatorChar, '/');
                        var url = "/_frontend/images/" + string.Join("/", relativePath
                            .Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                            .Select(Uri.EscapeDataString));
                        return new ImageSelectorItem(url, Path.GetFileName(path));
                    })
                    .OrderBy(image => image.DisplayName, StringComparer.OrdinalIgnoreCase)
                    .ToArray();

            var relativePath = Path.GetRelativePath(imageRoot, directory).Replace(Path.DirectorySeparatorChar, '/');
            return new ImageSelectorFolder(relativePath == "." ? string.Empty : relativePath, Path.GetFileName(directory), folders, images);
        }
    }

    public sealed record ImageSelectorFolder(
        string RelativePath,
        string Name,
        IReadOnlyList<ImageSelectorFolder> Folders,
        IReadOnlyList<ImageSelectorItem> Images);

    public sealed record ImageSelectorItem(string Url, string DisplayName);

    public sealed record ImageSelectorViewModel(
        string FieldName,
        string FieldId,
        string CurrentValue,
        ImageSelectorFolder RootFolder);
}
