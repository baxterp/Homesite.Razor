using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SiteSettingsDataModel = Homesite.Razor.Models.SiteSettingsModel;

namespace Homesite.Razor.Pages.Backend
{
    public class SiteSettingsModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public SiteSettingsModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public SiteSettingsModelData Settings { get; set; } = new();

        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadSettings();
        }

        public IActionResult OnPostSave()
        {
            if (!SiteSettingsHelper.SaveSiteSettingsData(_environment.ContentRootPath, new SiteSettingsDataModel
                {
                    AuthEnabled = Settings.AuthEnabled
                }))
            {
                ErrorMessage = "Unable to save site settings.";
                return Page();
            }

            StatusMessage = "Site settings saved.";
            return Page();
        }

        private void LoadSettings()
        {
            var settings = SiteSettingsHelper.GetSiteSettingsData(_environment.ContentRootPath);
            if (settings is null)
            {
                ErrorMessage = "Unable to load site settings.";
                return;
            }

            Settings = new SiteSettingsModelData { AuthEnabled = settings.AuthEnabled };
        }
    }

    public class SiteSettingsModelData
    {
        public bool AuthEnabled { get; set; }
    }
}
