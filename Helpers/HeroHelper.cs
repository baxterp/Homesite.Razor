using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class HeroHelper
    {
        public static HeroModel? GetHeroData(string contentRootPath)
        {
            var heroFilePath = GetHeroFilePath(contentRootPath);
            try
            {
                if (!File.Exists(heroFilePath))
                {
                    var defaultHeroData = GetDefaultHeroData();
                    return SaveHeroData(contentRootPath, defaultHeroData) ? defaultHeroData : null;
                }

                var json = File.ReadAllText(heroFilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var heroData = JsonSerializer.Deserialize<HeroModel>(json);
                    if (heroData is not null)
                    {
                        return heroData;
                    }
                }

                var defaultData = GetDefaultHeroData();
                return SaveHeroData(contentRootPath, defaultData) ? defaultData : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static HeroModel GetDefaultHeroData()
        {
            return new HeroModel
            {
                Title = "Baxter Pearson",
                Subtitle = "Fullstack Microsoft Software and Web Developer",
                BackgroundImageUrl = "/_frontend/images/hero/hero-bg.jpg",
                BackgroundImageAltText = "",
                LinkedInHomepage = "https://www.linkedin.com/in/brpsoft",
                GitHubHomepage = "https://github.com/baxterp",
                TelephoneNumber = "+447800533584",
                EmailAddress = "baxterrpearson@gmail.com"
            };
        }

        public static bool SaveHeroData(string contentRootPath, HeroModel heroModel)
        {
            try
            {
                var heroFilePath = GetHeroFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(heroFilePath);
                if (directoryPath is not null  && !Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(heroModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(heroFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetHeroFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "Hero.json");
        }
    }
}
