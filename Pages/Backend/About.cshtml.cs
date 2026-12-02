using Homesite.Razor.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AboutDataModel = Homesite.Razor.Models.AboutModel;

namespace Homesite.Razor.Pages.Backend
{
    public class AboutModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public AboutModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public AboutDataModel About { get; set; } = new();

        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadAboutData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(About.Title) || string.IsNullOrWhiteSpace(About.Caption1) 
                || string.IsNullOrWhiteSpace(About.Caption2) || string.IsNullOrWhiteSpace(About.Caption3))
            {
                ErrorMessage = "The title and all captions are required.";
                return Page();
            }

            if (!AboutHelper.SaveAboutData(_environment.ContentRootPath, About))
            {
                ErrorMessage = "Unable to save About section data.";
                return Page();
            }

            StatusMessage = "About section saved.";
            return Page();
        }

        private void LoadAboutData()
        {
            var aboutData = AboutHelper.GetAboutData(_environment.ContentRootPath);
            if (aboutData is null)
            {
                ErrorMessage = "Unable to load About section data.";
                return;
            }

            About = aboutData;
        }
    }
}
