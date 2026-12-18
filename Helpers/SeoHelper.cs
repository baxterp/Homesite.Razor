using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class SeoHelper
    {
        public static SeoModel? GetSeoData(string contentRootPath)
        {
            var seoFilePath = GetSeoFilePath(contentRootPath);
            try
            {
                if (!File.Exists(seoFilePath))
                {
                    var defaultSeoData = GetDefaultSeoData();
                    return SaveSeoData(contentRootPath, defaultSeoData) ? defaultSeoData : null;
                }

                var json = File.ReadAllText(seoFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<SeoModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static SeoModel GetDefaultSeoData()
        {
            const string title = "Baxter Pearson - Software Engineer";
            const string description = "Baxter Pearson, Fullstack Microsoft Software and Web Developer based in Coventry, UK.";
            const string canonicalUrl = "https://baxterpearson.co.uk/";

            return new SeoModel
            {
                Favicon = "https://baxterpearson.co.uk/_frontend/favicon.svg",
                Title = title,
                Description = description,
                Keywords = "Baxter Pearson, software engineer, fullstack developer, Microsoft developer, .NET developer, web developer, Coventry, UK",
                CanonicalUrl = canonicalUrl,
                Robots = "index, follow",
                OpenGraphTitle = title,
                OpenGraphDescription = description,
                OpenGraphImageUrl = "https://baxterpearson.co.uk/_frontend/images/hero/hero-bg.jpg",
                OpenGraphType = "website",
                TwitterCard = "summary_large_image",
                TwitterTitle = title,
                TwitterDescription = description,
                TwitterImageUrl = "https://baxterpearson.co.uk/_frontend/images/hero/hero-bg.jpg",
                Locale = "en_GB"
            };
        }

        public static bool SaveSeoData(string contentRootPath, SeoModel seoModel)
        {
            try
            {
                var seoFilePath = GetSeoFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(seoFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(seoModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(seoFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetSeoFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "Seo.json");
        }
    }
}
