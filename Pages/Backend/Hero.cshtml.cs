using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HeroDataModel = Homesite.Razor.Models.HeroModel;

namespace Homesite.Razor.Pages.Backend
{
    public class HeroModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public HeroModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public HeroDataModel Hero { get; set; } = new();

        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadHeroData();
        }

        public IActionResult OnPostSave()
        {
            if (!HeroHelper.SaveHeroData(_environment.ContentRootPath, Hero))
            {
                ErrorMessage = "Unable to save hero data.";
                return Page();
            }

            StatusMessage = "Hero data saved.";
            return Page();
        }

        private void LoadHeroData()
        {
            var heroData = HeroHelper.GetHeroData(_environment.ContentRootPath);
            if (heroData is null)
            {
                ErrorMessage = "Unable to load hero data.";
                return;
            }

            Hero = heroData;
        }
    }
}
