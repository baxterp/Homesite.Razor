using System.Security.Claims;
using Homesite.Razor.Helpers;
using Homesite.Razor.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Auth
{
    [AllowAnonymous]
    public class SetupModel : PageModel
    {
        private readonly JsonAdminAuthenticationProvider _authenticationProvider;
        private readonly IWebHostEnvironment _environment;

        public SetupModel(JsonAdminAuthenticationProvider authenticationProvider, IWebHostEnvironment environment)
        {
            _authenticationProvider = authenticationProvider;
            _environment = environment;
        }

        [BindProperty]
        public string UserName { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public string? ErrorMessage { get; private set; }

        public IActionResult OnGet()
        {
            if (SiteSettingsHelper.GetSiteSettingsData(_environment.ContentRootPath)?.AuthEnabled != true)
            {
                return LocalRedirect("/Admin");
            }

            return _authenticationProvider.HasUsers() ? RedirectToPage("/Auth/Login", new { returnUrl = ReturnUrl }) : Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (SiteSettingsHelper.GetSiteSettingsData(_environment.ContentRootPath)?.AuthEnabled != true)
            {
                return LocalRedirect("/Admin");
            }

            if (_authenticationProvider.HasUsers())
            {
                return RedirectToPage("/Auth/Login", new { returnUrl = ReturnUrl });
            }

            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "A username and password are required.";
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "The passwords do not match.";
                return Page();
            }

            if (!_authenticationProvider.CreateUser(UserName, Password))
            {
                ErrorMessage = "The admin account could not be created.";
                return Page();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, UserName.Trim()),
                new Claim(ClaimTypes.Role, "Administrator")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            return !string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl)
                ? LocalRedirect(ReturnUrl)
                : LocalRedirect("/Admin");
        }
    }
}
