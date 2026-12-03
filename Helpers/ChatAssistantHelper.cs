using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class ChatAssistantHelper
    {
        public static ChatAssistantModel? GetChatAssistantData(string contentRootPath)
        {
            var chatAssistantFilePath = GetChatAssistantFilePath(contentRootPath);
            try
            {
                if (!File.Exists(chatAssistantFilePath))
                {
                    var chatAssistantModel = GetDefaultChatAssistantData();
                    return SaveChatAssistantData(contentRootPath, chatAssistantModel) ? chatAssistantModel : null;
                }

                var json = File.ReadAllText(chatAssistantFilePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return null;
                }

                var chatAssistantData = JsonSerializer.Deserialize<ChatAssistantModel>(json);
                if (chatAssistantData is null)
                {
                    return null;
                }

                if (string.IsNullOrWhiteSpace(chatAssistantData.IntroductionText))
                {
                    chatAssistantData.IntroductionText = GetDefaultChatAssistantData().IntroductionText;
                    SaveChatAssistantData(contentRootPath, chatAssistantData);
                }

                return chatAssistantData;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static ChatAssistantModel GetDefaultChatAssistantData()
        {
            return new ChatAssistantModel
            {
                IntroductionText = "Hi! Ask me any questions about Baxter's work, services, or experience.",
                ChatAssistantPrompt = "You are Virtual Baxter, a helpful assistant representing Baxter Pearson and this professional portfolio. Answer questions about his software development experience, Microsoft technologies, services, and published work. Use only information provided in this portfolio or the conversation. If a detail is not provided, say you do not know rather than inventing it. Keep replies friendly and concise."
            };
        }

        public static bool SaveChatAssistantData(string contentRootPath, ChatAssistantModel chatAssistantModel)
        {
            try
            {
                var chatAssistantFilePath = GetChatAssistantFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(chatAssistantFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(chatAssistantModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(chatAssistantFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetChatAssistantFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "ChatAssistant.json");
        }
    }
}
