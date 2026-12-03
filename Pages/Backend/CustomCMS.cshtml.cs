using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend
{
    public class CustomCMSModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public CustomCMSModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public CMSModel CMS { get; set; } = new();

        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadCMSData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(CMS.Title) || string.IsNullOrWhiteSpace(CMS.Caption1)
                || string.IsNullOrWhiteSpace(CMS.Caption2) || string.IsNullOrWhiteSpace(CMS.Caption3)
                || string.IsNullOrWhiteSpace(CMS.DemoFrontendButtonText) || string.IsNullOrWhiteSpace(CMS.DemoAdminButtonText))
            {
                ErrorMessage = "Complete all required CMS text fields before saving.";
                return Page();
            }

            if (!CMSHelper.SaveCMSData(_environment.ContentRootPath, CMS))
            {
                ErrorMessage = "Unable to save Custom CMS data.";
                return Page();
            }

            StatusMessage = "Custom CMS data saved.";
            return Page();
        }

        private void LoadCMSData()
        {
            var cmsData = CMSHelper.GetCMSData(_environment.ContentRootPath);
            if (cmsData is null)
            {
                ErrorMessage = "Unable to load Custom CMS data.";
                return;
            }

            CMS = cmsData;
        }
    }
}
