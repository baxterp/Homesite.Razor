using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class PublishedWorkModelHelper
    {
        public static PublishedWorkModel? GetPublishedWorkData(string contentRootPath)
        {
            var publishedWorkFilePath = GetPublishedWorkFilePath(contentRootPath);
            try
            {
                if (!File.Exists(publishedWorkFilePath))
                {
                    var publishedWorkData = GetDefaultPublishedWorkData();
                    return SavePublishedWorkData(contentRootPath, publishedWorkData) ? publishedWorkData : null;
                }

                var json = File.ReadAllText(publishedWorkFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<PublishedWorkModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static PublishedWorkModel GetDefaultPublishedWorkData()
        {
            return new PublishedWorkModel
            {
                Title = "Published Work and Demos",
                Caption = "A collection of my published work, demos, and contributions to the development community.",
                WorkCards =
                [
                    new WorkCardModel
                    {
                        Title = "OpenAI ChatGPT Integration Demo Site",
                        ImageUrl = "https://images.unsplash.com/photo-1547082299-de196ea013d6?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "OpenAI ChatGPT Integration Demo Site",
                        Description = "ASP.NET Core application that uses OpenAI's ChatGPT to perform various useful tasks",
                        Technology = "ASP.NET Core MVC 8.0",
                        Tags = ["ASP.NET Core", "OpenAI API", "ChatGPT"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Live Demo", Url = "https://openai.baxterpearson.co.uk/" },
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/OpenAI.ChatGPT.Examples.Web" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Stockfish .NET Chess Demo Site",
                        ImageUrl = "https://images.unsplash.com/photo-1586165368502-1bad197a6461?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Stockfish .NET Chess Demo Site",
                        Description = "ASP.NET Core MVC 8.0 site which uses the Stockfish 19 chess engine to play chess games against an opponent. It's fully featured, including move validation, game history, AI opponent difficulty levels, dark mode, game analysis, and multiple chessboard designs.",
                        Technology = "ASP.NET Core MVC 8.0",
                        Tags = ["ASP.NET Core", "MVC", "Chess Engine"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Live Demo", Url = "https://chess.baxterpearson.co.uk/" },
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/Chess.Stockfish.Web" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "This web site",
                        ImageUrl = "https://images.unsplash.com/photo-1498050108023-c5249f4df085?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "This web site",
                        Description = "This website built by me using React JS, and Tailwind CSS with smooth animations and section transitions",
                        Tags = ["React", "Tailwind CSS", "Vite"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/ReactHomesite" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Public F1 News API published on RapidAPI.com",
                        ImageUrl = "https://images.unsplash.com/photo-1614200179396-2bdb77ebf81b?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Public F1 News API published on RapidAPI.com",
                        Technology = "ASP.NET Core 8.0 WebAPI",
                        Tags = ["API", "F1", "News"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Results", Url = "https://rssapi.baxterpearson.co.uk/api/cachednews/f1news/0/0", ApiUrl = "https://rssapi.baxterpearson.co.uk/api/cachednews/f1news/0/0", ApiTitle = "Public F1 News API published on RapidAPI.com - API Results" },
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/API.NewsFeed" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Public MotoGP News API published on RapidAPI.com",
                        ImageUrl = "https://images.unsplash.com/photo-1568772585407-9361f9bf3a87?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Public MotoGP News API published on RapidAPI.com",
                        Technology = "ASP.NET Core 8.0 WebAPI",
                        Tags = ["API", "MotoGP", "News"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Results", Url = "https://rssapi.baxterpearson.co.uk/api/cachednews/motogpnews/0/0", ApiUrl = "https://rssapi.baxterpearson.co.uk/api/cachednews/motogpnews/0/0", ApiTitle = "Public MotoGP News API published on RapidAPI.com - API Results" },
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/API.NewsFeed" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Public Cryptocurrency News API published on RapidAPI.com",
                        ImageUrl = "https://images.unsplash.com/photo-1621761191319-c6fb62004040?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Public Cryptocurrency News API published on RapidAPI.com",
                        Technology = "ASP.NET Core 8.0 WebAPI",
                        Tags = ["API", "Cryptocurrency", "News"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Results", Url = "https://rssapi.baxterpearson.co.uk/api/cachednews/cryptonews/0/0", ApiUrl = "https://rssapi.baxterpearson.co.uk/api/cachednews/cryptonews/0/0", ApiTitle = "Public Cryptocurrency News API published on RapidAPI.com - API Results" },
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/API.NewsFeed" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Secure Messenger published on Github",
                        ImageUrl = "https://images.unsplash.com/photo-1611746869696-d09bce200020?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Secure Messenger published on Github",
                        Technology = "WPF .NET 4.8",
                        Tags = ["Security", "Messaging", "Encryption"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/Secure.Messenger" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Dependency Injection Demo published on Github",
                        ImageUrl = "https://images.unsplash.com/photo-1537432376769-00f5c2f4c8d2?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Dependency Injection Demo published on Github",
                        Technology = "WPF .NET 4.8",
                        Tags = ["Dependency Injection", "Architecture", "Design Patterns"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/Dependency.Injection.Demo" }
                        ]
                    },
                    new WorkCardModel
                    {
                        Title = "Winforms Plugins Architecture Demo published on Github",
                        ImageUrl = "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?q=80&w=500&auto=format&fit=crop",
                        ImageAltText = "Winforms Plugins Architecture Demo published on Github",
                        Technology = "WPF .NET 4.8",
                        Tags = ["Plugins", "Architecture", "Winforms"],
                        Links =
                        [
                            new WorkLinkModel { Label = "Code", Url = "https://github.com/baxterp/Winforms.Plugins" }
                        ]
                    }
                ]
            };
        }

        public static bool SavePublishedWorkData(string contentRootPath, PublishedWorkModel publishedWorkData)
        {
            try
            {
                var publishedWorkFilePath = GetPublishedWorkFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(publishedWorkFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(publishedWorkData, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(publishedWorkFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetPublishedWorkFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "PublishedWork.json");
        }
    }
}
