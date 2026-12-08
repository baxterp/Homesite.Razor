using Homesite.Razor.Helpers;

namespace Homesite.Razor.Models
{
    public class SiteDataModel
    {
        private readonly IWebHostEnvironment _environment;
        public SiteDataModel(IWebHostEnvironment environment)
        {
            _environment = environment;

            Hero = HeroHelper.GetHeroData(_environment.ContentRootPath);
            ChatAssistant = ChatAssistantHelper.GetChatAssistantData(_environment.ContentRootPath, true);
            About = AboutHelper.GetAboutData(_environment.ContentRootPath);
            Services = ServicesHelper.GetServicesData(_environment.ContentRootPath);
            CustomCMS = CMSHelper.GetCMSData(_environment.ContentRootPath);
            PublishedWork = PublishedWorkModelHelper.GetPublishedWorkData(_environment.ContentRootPath);
            NewsWidgets = NewsWidgetsHelper.GetNewsWidgetsData(_environment.ContentRootPath);
            Testimonials = TestimonialsHelper.GetTestimonialsData(_environment.ContentRootPath);
            Location = LocationHelper.GetLocationData(_environment.ContentRootPath);
            Seo = SeoHelper.GetSeoData(_environment.ContentRootPath);
        }

        public HeroModel Hero { get; set; }
        public AboutModel About { get; set; }
        public ServicesModel Services { get; set; }
        public CMSModel CustomCMS { get; set; }
        public PublishedWorkModel PublishedWork { get; set; }
        public NewsWidgetsModel NewsWidgets { get; set; }
        public ChatAssistantModel ChatAssistant { get; set; }
        public TestimonialsModel Testimonials { get; set; }
        public LocationModel Location { get; set; }
        public SeoModel? Seo { get; set; }
    }
}
