using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class NewsWidgetsHelper
    {
        public static NewsWidgetsModel? GetNewsWidgetsData(string contentRootPath)
        {
            var newsWidgetsFilePath = GetNewsWidgetsFilePath(contentRootPath);
            try
            {
                if (!File.Exists(newsWidgetsFilePath))
                {
                    var defaultNewsWidgetsData = GetDefaultNewsWidgetsData();
                    return SaveNewsWidgetsData(contentRootPath, defaultNewsWidgetsData) ? defaultNewsWidgetsData : null;
                }

                var json = File.ReadAllText(newsWidgetsFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<NewsWidgetsModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static NewsWidgetsModel GetDefaultNewsWidgetsData()
        {
            return new NewsWidgetsModel
            {
                Title = "News Widgets",
                Caption = "Here are my Formula 1, Cryptocurrency, Technology, and UK News widgets, which can be embedded in any website. The news sources are updated 24 times per day.",
                NewsWidgetItems =
                [
                    new NewsWidgetItems
                    {
                        Title = "F1 News",
                        iFrameURL = "https://baxterpearson.co.uk/Backend/NewsWidgets/F1News"
                    },
                    new NewsWidgetItems
                    {
                        Title = "Cryptocurrency News",
                        iFrameURL = "https://baxterpearson.co.uk/Backend/NewsWidgets/CryptoNews"
                    },
                    new NewsWidgetItems
                    {
                        Title = "Technology News",
                        iFrameURL = "https://baxterpearson.co.uk/Backend/NewsWidgets/TechNews"
                    },
                    new NewsWidgetItems
                    {
                        Title = "UK News",
                        iFrameURL = "https://baxterpearson.co.uk/Backend/NewsWidgets/UKNews"
                    }
                ]
            };
        }

        public static bool SaveNewsWidgetsData(string contentRootPath, NewsWidgetsModel newsWidgetsModel)
        {
            try
            {
                var newsWidgetsFilePath = GetNewsWidgetsFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(newsWidgetsFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(newsWidgetsModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(newsWidgetsFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetNewsWidgetsFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "NewsWidgets.json");
        }
    }
}
