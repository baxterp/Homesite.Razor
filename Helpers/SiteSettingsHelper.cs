using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class SiteSettingsHelper
    {
        public static SiteSettingsModel? GetSiteSettingsData(string contentRootPath)
        {
            var settingsPath = GetSettingsFilePath(contentRootPath);
            try
            {
                if (!File.Exists(settingsPath))
                {
                    var defaultSettings = new SiteSettingsModel();
                    return SaveSiteSettingsData(contentRootPath, defaultSettings) ? defaultSettings : null;
                }

                var json = File.ReadAllText(settingsPath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<SiteSettingsModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static bool SaveSiteSettingsData(string contentRootPath, SiteSettingsModel settings)
        {
            try
            {
                var settingsPath = GetSettingsFilePath(contentRootPath);
                var directory = Path.GetDirectoryName(settingsPath);
                if (directory is not null)
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(settingsPath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetSettingsFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "SiteSettings.json");
        }
    }
}
