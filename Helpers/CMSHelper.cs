using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class CMSHelper
    {
        public static CMSModel? GetCMSData(string contentRootPath)
        {
            var cmsFilePath = GetCMSFilePath(contentRootPath);
            try
            {
                if (!File.Exists(cmsFilePath))
                {
                    var defaultCMSData = GetDefaultCMSData();
                    return SaveCMSData(contentRootPath, defaultCMSData) ? defaultCMSData : null;
                }

                var json = File.ReadAllText(cmsFilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var cmsData = JsonSerializer.Deserialize<CMSModel>(json);
                    if (cmsData is not null)
                    {
                        return cmsData;
                    }
                }

                var defaultData = GetDefaultCMSData();
                return SaveCMSData(contentRootPath, defaultData) ? defaultData : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static CMSModel GetDefaultCMSData()
        {
            return new CMSModel
            {
                Title = "Custom CMS",
                Caption1 = "A service where I provide a bespoke website design and custom Content Management System (CMS) tailored to each person's needs. Built using the latest Microsoft .NET technologies, with long-term support and web hosting provided as part of the service.",
                Caption2 = "If you are interested, just contact me using one of the ways provided in the first section above, and I can easily provide a working demo version for you to try out for yourself.",
                Caption3 = "The buttons below provide access to the demo versions of the Custom CMS and Admin Portal, which are readonly.",
                DemoFrontendImageURL = "https://images.unsplash.com/photo-1561070791-2526d30994b5?q=80&w=800&auto=format&fit=crop",
                DemoFrontendButtonText = "https://youtubercms.baxterpearson.co.uk",
                DemoAdminImageURL = "/_frontend/images/cms-demoadmin.png",
                DemoAdminButtonText = "https://youtubercms.baxterpearson.co.uk/DemoAdmin"
            };
        }

        public static bool SaveCMSData(string contentRootPath, CMSModel cmsModel)
        {
            try
            {
                var cmsFilePath = GetCMSFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(cmsFilePath);
                if (directoryPath is not null && !Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(cmsModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(cmsFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetCMSFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "CMS.json");
        }
    }
}
