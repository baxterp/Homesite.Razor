using Homesite.Razor.NewsClients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend.NewsWidgets
{
    public class F1NewsModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public F1NewsModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<F1NewsItem> NewsItems { get; private set; } = [];
        public string? ErrorMessage { get; private set; }

        public async Task OnGetAsync()
        {
            var rapidApiKey = _configuration["RapidAPI:ApiKey"];
            if (string.IsNullOrWhiteSpace(rapidApiKey))
            {
                ErrorMessage = "The RapidAPI key is not configured. Set RapidAPI:ApiKey to load F1 news.";
                return;
            }

            try
            {
                var response = await F1NewsReader.GetF1News(rapidApiKey);
                NewsItems = response?.F1News ?? [];
                NewsItems = NewsItems.OrderByDescending(o => o.PubDate).ThenByDescending(o => string.IsNullOrEmpty(o.ImageURL) ? 0 : 1).ToList();
            }
            catch (Exception)
            {
                ErrorMessage = "Unable to load F1 news right now.";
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
