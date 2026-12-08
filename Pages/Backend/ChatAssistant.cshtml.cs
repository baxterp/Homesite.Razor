using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChatAssistantDataModel = Homesite.Razor.Models.ChatAssistantModel;

namespace Homesite.Razor.Pages.Backend
{
    public class ChatAssistantModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ChatAssistantModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public ChatAssistantDataModel Assistant { get; set; } = new();

        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadAssistantData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(Assistant.IntroductionText) || string.IsNullOrWhiteSpace(Assistant.ChatAssistantPrompt))
            {
                ErrorMessage = "The introduction text and assistant prompt are required.";
                return Page();
            }

            if (!ChatAssistantHelper.SaveChatAssistantData(_environment.ContentRootPath, Assistant))
            {
                ErrorMessage = "Unable to save Chat Assistant data.";
                return Page();
            }

            StatusMessage = "Chat Assistant data saved.";
            return Page();
        }

        private void LoadAssistantData()
        {
            var assistantData = ChatAssistantHelper.GetChatAssistantData(_environment.ContentRootPath, false);
            if (assistantData is null)
            {
                ErrorMessage = "Unable to load the assistant prompt.";
                return;
            }

            Assistant = assistantData;
        }
    }
}
