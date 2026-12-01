using Homesite.Razor.Helpers;

namespace Homesite.Razor.Models
{
    public class SiteDataModel
    {
        public SiteDataModel()
        {
            Hero = HeroHelper.GetDefaultHeroData();
            ChatAssistant = ChatAssistantHelper.GetDefaultChatAssistantData();
        }
        public HeroModel Hero { get; set; }
        public ChatAssistantModel ChatAssistant { get; set; }
    }
}
