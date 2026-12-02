namespace Homesite.Razor.Models
{
    public class PublishedWorkModel
    {
        public string Title { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public IEnumerable<WorkCardModel> WorkCards { get; set; } = Enumerable.Empty<WorkCardModel>();
    }
}
