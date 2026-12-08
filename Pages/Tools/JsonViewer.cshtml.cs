using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Tools
{
    public class JsonViewerModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public JsonViewerModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty(SupportsGet = true)]
        public string? SelectedFile { get; set; }

        public IReadOnlyList<string> JsonFiles { get; private set; } = [];
        public string? JsonContent { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadJsonFiles();
            if (string.IsNullOrWhiteSpace(SelectedFile))
            {
                return;
            }

            if (!JsonFiles.Contains(SelectedFile, StringComparer.OrdinalIgnoreCase))
            {
                ErrorMessage = "Select a JSON file from the list.";
                SelectedFile = null;
                return;
            }

            try
            {
                var filePath = Path.Combine(GetDataFilesDirectory(), SelectedFile);
                var json = System.IO.File.ReadAllText(filePath);
                using var document = JsonDocument.Parse(json);
                JsonContent = JsonSerializer.Serialize(document.RootElement, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
            catch (JsonException)
            {
                ErrorMessage = "The selected file does not contain valid JSON.";
            }
            catch (IOException)
            {
                ErrorMessage = "Unable to read the selected JSON file.";
            }
        }

        private void LoadJsonFiles()
        {
            var directory = GetDataFilesDirectory();
            if (!Directory.Exists(directory))
            {
                ErrorMessage = "The DataFiles directory could not be found.";
                return;
            }

            JsonFiles = Directory.EnumerateFiles(directory, "*.json", SearchOption.TopDirectoryOnly)
                .Select(Path.GetFileName)
                .Where(fileName => !string.IsNullOrWhiteSpace(fileName))
                .OrderBy(fileName => fileName, StringComparer.OrdinalIgnoreCase)
                .ToArray()!;
        }

        private string GetDataFilesDirectory()
        {
            return Path.Combine(_environment.ContentRootPath, "DataFiles");
        }
    }
}
