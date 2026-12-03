using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class LocationHelper
    {
        public static LocationModel? GetLocationData(string contentRootPath)
        {
            var locationFilePath = GetLocationFilePath(contentRootPath);
            try
            {
                if (!File.Exists(locationFilePath))
                {
                    var defaultLocationData = GetDefaultLocationData();
                    return SaveLocationData(contentRootPath, defaultLocationData) ? defaultLocationData : null;
                }

                var json = File.ReadAllText(locationFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<LocationModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static LocationModel GetDefaultLocationData()
        {
            return new LocationModel
            {
                Title = "Location",
                Caption = "Based in Coventry, UK",
                Location = "Coventry",
                PostcodeShort = "CV3"
            };
        }

        public static bool SaveLocationData(string contentRootPath, LocationModel locationModel)
        {
            try
            {
                var locationFilePath = GetLocationFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(locationFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(locationModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(locationFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetLocationFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "Location.json");
        }
    }
}
