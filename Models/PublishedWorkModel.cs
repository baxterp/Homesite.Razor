namespace Homesite.Razor.Models
{
    public class PublishedWorkModel
    {
        public string Title { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public List<WorkCardModel> WorkCards { get; set; } = [];
    }
}
