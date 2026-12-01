using Homesite.Razor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages
{
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
            SiteDataModel = new SiteDataModel();
        }

        public SiteDataModel SiteDataModel { get; set; }
    }
}
