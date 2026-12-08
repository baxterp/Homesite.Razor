using System.Text.Json;
using Homesite.Razor.Models;
using Homesite.Razor.Pages.Backend;

namespace Homesite.Razor.Helpers
{
    public static class ChatAssistantHelper
    {
        public static Homesite.Razor.Models.ChatAssistantModel? GetChatAssistantData(string contentRootPath, bool isChatAssistant)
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

                var chatAssistantData = JsonSerializer.Deserialize<Homesite.Razor.Models.ChatAssistantModel>(json);
                if (chatAssistantData is null)
                {
                    return null;
                }

                if (string.IsNullOrWhiteSpace(chatAssistantData.IntroductionText))
                {
                    chatAssistantData.IntroductionText = GetDefaultChatAssistantData().IntroductionText;
                    SaveChatAssistantData(contentRootPath, chatAssistantData);
                }

                string defaultChatAssistantFilePath = Path.Combine(AppContext.BaseDirectory, "TextFiles", "AssistantInstructions.txt");
                string chatAssistantPrompt = File.Exists(defaultChatAssistantFilePath) ? File.ReadAllText(defaultChatAssistantFilePath) : string.Empty;

                string userProvidedInformation = chatAssistantData.ChatAssistantPrompt;
                chatAssistantPrompt = chatAssistantPrompt.Replace("****************************", userProvidedInformation);

                var newChatAssistantData = new Homesite.Razor.Models.ChatAssistantModel
                {
                    Title = chatAssistantData.Title,
                    Caption = chatAssistantData.Caption,
                    IntroductionText = chatAssistantData.IntroductionText,
                    ChatAssistantPrompt = chatAssistantPrompt
                };

                if(isChatAssistant)
                    return newChatAssistantData;
                return chatAssistantData;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static Homesite.Razor.Models.ChatAssistantModel GetDefaultChatAssistantData()
        {
            string userChatAssistantFilePath = Path.Combine(AppContext.BaseDirectory, "TextFiles", "Baxter.txt");
            string chatAssistantPrompt = File.Exists(userChatAssistantFilePath) ? File.ReadAllText(userChatAssistantFilePath) : string.Empty;

            return new Homesite.Razor.Models.ChatAssistantModel
            {
                IntroductionText = "Hi! Ask me any questions about Baxter's work, services, or experience.",
                ChatAssistantPrompt = chatAssistantPrompt,
                Title = "Chat Assistant",
                Caption = "Ask me anything about Baxter's work, services, or experience."
            };
        }

        public static bool SaveChatAssistantData(string contentRootPath, Homesite.Razor.Models.ChatAssistantModel chatAssistantModel)
        {
            try
            {
                //string defaultChatAssistantFilePath = Path.Combine(AppContext.BaseDirectory, "TextFiles", "AssistantInstructions.txt");
                //string chatAssistantPrompt = File.Exists(defaultChatAssistantFilePath) ? File.ReadAllText(defaultChatAssistantFilePath) : string.Empty;
                //chatAssistantPrompt = chatAssistantPrompt.Replace("****************************", chatAssistantModel.ChatAssistantPrompt);

                //Homesite.Razor.Models.ChatAssistantModel updatedChatAssistantModel = new Homesite.Razor.Models.ChatAssistantModel
                //{
                //    Title = chatAssistantModel.Title,
                //    Caption = chatAssistantModel.Caption,
                //    IntroductionText = chatAssistantModel.IntroductionText,
                //    ChatAssistantPrompt = chatAssistantPrompt
                //};

                string chatAssistantFilePath = GetChatAssistantFilePath(contentRootPath);
                string? directoryPath = Path.GetDirectoryName(chatAssistantFilePath);

                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                string json = JsonSerializer.Serialize(chatAssistantModel, new JsonSerializerOptions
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
