namespace Homesite.Razor.Models
{
    public class WorkCardModel
    {
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ImageAltText { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Technology { get; set; }
        public List<string> Tags { get; set; } = [];
        public WorkLinkModel ButtonLink { get; set; } = new();
        public WorkLinkModel? ApiLink { get; set; }
    }

    public class WorkLinkModel
    {
        public string Label { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string? ApiUrl { get; set; }
        public string? ApiTitle { get; set; }
    }
}
