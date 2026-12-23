using DomainSecrestsStore.Client;
using Homesite.Razor.Helpers;
using Homesite.Razor.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    foreach (var page in new[]
    {
        "/Backend/About",
        "/Backend/ChatAssistant",
        "/Backend/CustomCMS",
        "/Backend/Hero",
        "/Backend/ImageUpload",
        "/Backend/Index",
        "/Backend/Location",
        "/Backend/NewsWidgets",
        "/Backend/PublishedWork",
        "/Backend/Services",
        "/Backend/Testimonials",
        "/Backend/SiteSettings"
    })
    {
        options.Conventions.AuthorizePage(page, "AdminAccess");
    }
});
builder.Services.AddControllers();
builder.Services.AddSingleton<JsonAdminAuthenticationProvider>();
builder.Services.AddSingleton<IAuthorizationHandler, SiteSettingsAuthorizationHandler>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminAccess", policy =>
    {
        policy.AddRequirements(new SiteSettingsAuthorizationRequirement());
    });
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Denied";
        options.Cookie.Name = "Homesite.AdminAuth";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });


builder.Services.AddDomainSecrets(o => builder.Configuration.GetSection("SecretStore").Bind(o));
builder.Services.AddHttpClient<OpenAIService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

app.Run();
