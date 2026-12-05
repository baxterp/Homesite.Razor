using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Homesite.Razor.Services;

namespace Homesite.Razor.Controllers
{
    public class DemoAdminAuthController : Controller
    {
        private readonly JsonAdminAuthenticationProvider _authenticationProvider;

        public DemoAdminAuthController(JsonAdminAuthenticationProvider authenticationProvider)
        {
            _authenticationProvider = authenticationProvider;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToLocal(returnUrl);
            }

            ViewData["ReturnUrl"] = returnUrl;
            ViewData["NeedsSetup"] = !_authenticationProvider.HasUsers();
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string userName, string password, string? returnUrl = null)
        {
            if (!_authenticationProvider.HasUsers())
            {
                return RedirectToAction(nameof(Setup), new { returnUrl });
            }

            var user = _authenticationProvider.ValidateCredentials(userName, password);
            if (user is null)
            {
                ViewData["ReturnUrl"] = returnUrl;
                ViewData["NeedsSetup"] = false;
                ModelState.AddModelError(string.Empty, "The username or password is incorrect.");
                return View();
            }

            await SignInAsync(user.UserName);
            return RedirectToLocal(returnUrl);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Setup(string? returnUrl = null)
        {
            if (_authenticationProvider.HasUsers())
            {
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(string userName, string password, string confirmPassword, string? returnUrl = null)
        {
            if (_authenticationProvider.HasUsers())
            {
                return RedirectToAction(nameof(Login), new { returnUrl });
            }

            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(string.Empty, "A username and password are required.");
            }

            if (password != confirmPassword)
            {
                ModelState.AddModelError(string.Empty, "The passwords do not match.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            if (!_authenticationProvider.CreateUser(userName, password))
            {
                ModelState.AddModelError(string.Empty, "The admin account could not be created.");
                ViewData["ReturnUrl"] = returnUrl;
                return View();
            }

            await SignInAsync(userName.Trim());
            return RedirectToLocal(returnUrl);
        }

        [Authorize]
        [HttpGet]
        [ActionName("Logout")]
        public async Task<IActionResult> LogoutGet()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Denied()
        {
            return View();
        }

        private async Task SignInAsync(string userName)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, "Administrator")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("Index", "DemoAdmin");
        }
    }
}
