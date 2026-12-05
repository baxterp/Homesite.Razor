using Microsoft.AspNetCore.Authorization;

namespace Homesite.Razor.Services
{
    public sealed class SiteSettingsAuthorizationRequirement : IAuthorizationRequirement
    {
    }

    public sealed class SiteSettingsAuthorizationHandler : AuthorizationHandler<SiteSettingsAuthorizationRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            SiteSettingsAuthorizationRequirement requirement)
        {
            //var siteSettings = SiteSettingsHelper.GetSiteSettingsData();

            //if (siteSettings is not null && !siteSettings.AuthEnabled)
            //{
            //    context.Succeed(requirement);
            //}
            //else 
            if (context.User.Identity?.IsAuthenticated == true)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
