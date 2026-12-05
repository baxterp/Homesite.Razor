using Homesite.Razor.NewsClients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend.NewsWidgets
{
    public class UKNewsModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public UKNewsModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<UKNewsItem> NewsItems { get; private set; } = [];
        public string? ErrorMessage { get; private set; }

        public async Task OnGetAsync()
        {
            var rapidApiKey = _configuration["RapidAPI:ApiKey"];
            if (string.IsNullOrWhiteSpace(rapidApiKey))
            {
                ErrorMessage = "The RapidAPI key is not configured. Set RapidAPI:ApiKey to load UK news.";
                return;
            }

            try
            {
                var response = await UKNewsReader.GetUKNews(rapidApiKey);
                NewsItems = response?.UKNews ?? [];
                NewsItems = NewsItems.OrderByDescending(item => item.PubDate)
                    .ThenByDescending(item => string.IsNullOrEmpty(item.ImageURL) ? 0 : 1)
                    .ToList();
            }
            catch (Exception)
            {
                ErrorMessage = "Unable to load UK news right now.";
            }
        }

        public static string? GetSafeLink(string? link)
        {
            return Uri.TryCreate(link, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
                    ? uri.ToString()
                    : null;
        }
    }
}
