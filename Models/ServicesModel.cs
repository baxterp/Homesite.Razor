namespace Homesite.Razor.Models
{
    public class ServicesModel
    {
        public string Title { get; set; }
        public string Caption { get; set; }
        public IEnumerable<ServiceItem> ServiceItems { get; set; }
    }

    public class ServiceItem
    {
        public string Caption { get; set; }
        public string Title { get; set; }
        public string IconName { get; set; }
    }
}
