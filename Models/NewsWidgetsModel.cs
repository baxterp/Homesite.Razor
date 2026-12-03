namespace Homesite.Razor.Models
{
    public class NewsWidgetsModel
    {
        public string Title { get; set; }
        public string Caption { get; set; }
        public IEnumerable<NewsWidgetItems> NewsWidgetItems { get; set; }
    }

    public class NewsWidgetItems
    {
        public string Title { get; set; }
        public string iFrameURL { get; set; }
    }
}
