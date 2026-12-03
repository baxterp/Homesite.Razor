using Homesite.Razor.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LocationDataModel = Homesite.Razor.Models.LocationModel;

namespace Homesite.Razor.Pages.Backend
{
    public class LocationModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public LocationModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public LocationDataModel Location { get; set; } = new();

        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadLocationData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(Location.Title)
                || string.IsNullOrWhiteSpace(Location.Caption)
                || string.IsNullOrWhiteSpace(Location.Location)
                || string.IsNullOrWhiteSpace(Location.PostcodeShort))
            {
                ErrorMessage = "All location fields are required.";
                return Page();
            }

            if (!LocationHelper.SaveLocationData(_environment.ContentRootPath, Location))
            {
                ErrorMessage = "Unable to save Location section data.";
                return Page();
            }

            StatusMessage = "Location section saved.";
            return Page();
        }

        private void LoadLocationData()
        {
            var locationData = LocationHelper.GetLocationData(_environment.ContentRootPath);
            if (locationData is null)
            {
                ErrorMessage = "Unable to load Location section data.";
                return;
            }

            Location = locationData;
        }
    }
}
