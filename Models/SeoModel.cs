namespace Homesite.Razor.Models
{
    public class SeoModel
    {
        public string Favicon { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Keywords { get; set; } = string.Empty;
        public string CanonicalUrl { get; set; } = string.Empty;
        public string Robots { get; set; } = "index, follow";
        public string OpenGraphTitle { get; set; } = string.Empty;
        public string OpenGraphDescription { get; set; } = string.Empty;
        public string OpenGraphImageUrl { get; set; } = string.Empty;
        public string OpenGraphType { get; set; } = "website";
        public string TwitterCard { get; set; } = "summary_large_image";
        public string TwitterTitle { get; set; } = string.Empty;
        public string TwitterDescription { get; set; } = string.Empty;
        public string TwitterImageUrl { get; set; } = string.Empty;
        public string Locale { get; set; } = "en_GB";
    }
}
