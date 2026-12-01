using System.Text.Json;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;

namespace Homesite.Razor.Helpers
{
    public class ChatAssistantHelper
    {
        private readonly string _chatAssistantFilePath;

        public ChatAssistantHelper(IWebHostEnvironment environment)
        {
            _chatAssistantFilePath = Path.Combine(environment.ContentRootPath, "DataFiles", "ChatAssistant.json");
        }

        public ChatAssistantModel? GetChatAssistantData()
        {
            try
            {
                if (!File.Exists(_chatAssistantFilePath))
                {
                    var chatAssistantModel = GetDefaultChatAssistantData();
                    return SaveChatAssistantData(chatAssistantModel) ? chatAssistantModel : null;
                }

                var json = File.ReadAllText(_chatAssistantFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<ChatAssistantModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public ChatAssistantModel GetDefaultChatAssistantData()
        {
            return new ChatAssistantModel
            {
                ChatAssistantPrompt = "You are Virtual Baxter, a helpful assistant representing Baxter Pearson and this professional portfolio. Answer questions about his software development experience, Microsoft technologies, services, and published work. Use only information provided in this portfolio or the conversation. If a detail is not provided, say you do not know rather than inventing it. Keep replies friendly and concise."
            };
        }

        public bool SaveChatAssistantData(ChatAssistantModel chatAssistantModel)
        {
            try
            {
                var directoryPath = Path.GetDirectoryName(_chatAssistantFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(chatAssistantModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(_chatAssistantFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
