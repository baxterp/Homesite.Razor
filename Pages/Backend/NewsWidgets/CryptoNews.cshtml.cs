using Homesite.Razor.NewsClients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend.NewsWidgets
{
    public class CryptoNewsModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public CryptoNewsModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<CryptoNewsItem> NewsItems { get; private set; } = [];
        public string? ErrorMessage { get; private set; }

        public async Task OnGetAsync()
        {
            var rapidApiKey = _configuration["RapidAPI:ApiKey"];
            if (string.IsNullOrWhiteSpace(rapidApiKey))
            {
                ErrorMessage = "The RapidAPI key is not configured. Set RapidAPI:ApiKey to load crypto news.";
                return;
            }

            try
            {
                var response = await CryptoNewsReader.GetCryptoNews(rapidApiKey);
                NewsItems = response?.CryptoNews ?? [];
                NewsItems = NewsItems.OrderByDescending(item => item.PubDate)
                    .ThenByDescending(item => string.IsNullOrEmpty(item.ImageURL) ? 0 : 1)
                    .ToList();
            }
            catch (Exception)
            {
                ErrorMessage = "Unable to load crypto news right now.";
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
