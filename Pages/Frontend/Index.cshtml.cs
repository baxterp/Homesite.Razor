using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public IndexModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public void OnGet()
        {
            SiteDataModel = new SiteDataModel(_environment);
        }

        public SiteDataModel SiteDataModel { get; set; }
    }
}
