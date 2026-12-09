using Microsoft.AspNetCore.Authorization;
using Homesite.Razor.Helpers;
using Microsoft.AspNetCore.Hosting;

namespace Homesite.Razor.Services
{
    public sealed class SiteSettingsAuthorizationRequirement : IAuthorizationRequirement
    {
    }

    public sealed class SiteSettingsAuthorizationHandler : AuthorizationHandler<SiteSettingsAuthorizationRequirement>
    {
        private readonly IWebHostEnvironment _environment;

        public SiteSettingsAuthorizationHandler(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            SiteSettingsAuthorizationRequirement requirement)
        {
            var settings = SiteSettingsHelper.GetSiteSettingsData(_environment.ContentRootPath);
            if (settings is not null && (!settings.AuthEnabled || context.User.Identity?.IsAuthenticated == true))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
