using Homesite.Razor.Helpers;

namespace Homesite.Razor.Models
{
    public class SiteDataModel
    {
        public SiteDataModel()
        {
            Hero = HeroHelper.GetDefaultHeroData();
            ChatAssistant = ChatAssistantHelper.GetDefaultChatAssistantData();
            About = AboutHelper.GetDefaultAboutData();
            PublishedWork = PublishedWorkModelHelper.GetDefaultPublishedWorkData();
        }
        public HeroModel Hero { get; set; }
        public AboutModel About { get; set; }
        public PublishedWorkModel PublishedWork { get; set; }
        public ChatAssistantModel ChatAssistant { get; set; }
    }
}
