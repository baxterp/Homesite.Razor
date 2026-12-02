using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class AboutHelper
    {
        public static AboutModel? GetAboutData(string contentRootPath)
        {
            var aboutFilePath = GetAboutFilePath(contentRootPath);
            try
            {
                if (!File.Exists(aboutFilePath))
                {
                    var defaultAboutData = GetDefaultAboutData();
                    return SaveAboutData(contentRootPath, defaultAboutData) ? defaultAboutData : null;
                }

                var json = File.ReadAllText(aboutFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<AboutModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static AboutModel GetDefaultAboutData()
        {
            return new AboutModel
            {
                Title = "About Me",
                Caption1 = "I have been a commercial software developer since year 2000. I have experience with many software, and web platforms, encompassing the latest industry trends.\n\nI pride myself on producing software to the highest standards. For examples of my work and services offered please see below.\n\nI will consider new projects of all types which fit my skillset. Please contact me for further discussion.",
                Caption2 = "I pride myself on producing software to the highest standards. For examples of my work and services offered please see below.",
                Caption3 = "I will consider new projects of all types which fit my skillset. Please contact me for further discussion."
            };
        }

        public static bool SaveAboutData(string contentRootPath, AboutModel aboutModel)
        {
            try
            {
                var aboutFilePath = GetAboutFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(aboutFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(aboutModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(aboutFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetAboutFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "About.json");
        }
    }
}
