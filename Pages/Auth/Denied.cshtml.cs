using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Auth
{
    [AllowAnonymous]
    public class DeniedModel : PageModel
    {
    }
}
