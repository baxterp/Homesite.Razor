using System.Security.Claims;
using Homesite.Razor.Helpers;
using Homesite.Razor.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Auth
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly JsonAdminAuthenticationProvider _authenticationProvider;
        private readonly IWebHostEnvironment _environment;

        public LoginModel(JsonAdminAuthenticationProvider authenticationProvider, IWebHostEnvironment environment)
        {
            _authenticationProvider = authenticationProvider;
            _environment = environment;
        }

        [BindProperty]
        public string UserName { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public string? ErrorMessage { get; private set; }

        public IActionResult OnGet()
        {
            if (!IsAuthenticationEnabled())
            {
                return LocalRedirect("/Admin");
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                return LocalRedirect(GetReturnUrl());
            }

            if (!_authenticationProvider.HasUsers())
            {
                return RedirectToPage("/Auth/Setup", new { returnUrl = ReturnUrl });
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!IsAuthenticationEnabled())
            {
                return LocalRedirect("/Admin");
            }

            if (!_authenticationProvider.HasUsers())
            {
                return RedirectToPage("/Auth/Setup", new { returnUrl = ReturnUrl });
            }

            var user = _authenticationProvider.ValidateCredentials(UserName, Password);
            if (user is null)
            {
                ErrorMessage = "The username or password is incorrect.";
                return Page();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, "Administrator")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            return LocalRedirect(GetReturnUrl());
        }

        private string GetReturnUrl()
        {
            return !string.IsNullOrWhiteSpace(ReturnUrl) && Url.IsLocalUrl(ReturnUrl)
                ? ReturnUrl
                : "/Admin";
        }

        private bool IsAuthenticationEnabled()
        {
            return SiteSettingsHelper.GetSiteSettingsData(_environment.ContentRootPath)?.AuthEnabled == true;
        }
    }
}
