using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class ServicesHelper
    {
        public static ServicesModel? GetServicesData(string contentRootPath)
        {
            var servicesFilePath = GetServicesFilePath(contentRootPath);
            try
            {
                if (!File.Exists(servicesFilePath))
                {
                    var defaultServicesData = GetDefaultServicesData();
                    return SaveServicesData(contentRootPath, defaultServicesData) ? defaultServicesData : null;
                }

                var json = File.ReadAllText(servicesFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<ServicesModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static ServicesModel GetDefaultServicesData()
        {
            return new ServicesModel
            {
                Title = "My Expertise",
                Caption = "I offer a wide range of development services with extensive experience in Microsoft technologies.",
                ServiceItems =
                [
                    new ServiceItem
                    {
                        Title = "ASP.NET MVC Razor",
                        Caption = "Experienced in creating and updating Microsoft MVC Razor web application solutions.",
                        IconName = "web"
                    },
                    new ServiceItem
                    {
                        Title = "ASP.NET MVC Core",
                        Caption = "Experience since 2019 creating and updating Microsoft MVC Core web application solutions.",
                        IconName = "web"
                    },
                    new ServiceItem
                    {
                        Title = "Javascript",
                        Caption = "Commercial experience in developing and maintaining Javascript for web applications.",
                        IconName = "code"
                    },
                    new ServiceItem
                    {
                        Title = "Javascript Frameworks",
                        Caption = "Commercial experience in developing and maintaining Javascript frameworks, including ReactJS, Angular, and JQuery for web applications.",
                        IconName = "account_tree"
                    },
                    new ServiceItem
                    {
                        Title = "SQL Server",
                        Caption = "Experience with all versions of Microsoft SQL Server since 2000 release.",
                        IconName = "database"
                    },
                    new ServiceItem
                    {
                        Title = "C# .NET",
                        Caption = "Experienced since 2006 creating and updating Microsoft C# .NET solutions.",
                        IconName = "code"
                    },
                    new ServiceItem
                    {
                        Title = "Transactional SQL",
                        Caption = "Experience since 2008 using Microsoft T-SQL with many successful commercial projects.",
                        IconName = "table_chart"
                    },
                    new ServiceItem
                    {
                        Title = "WPF Applications",
                        Caption = "Experience since 2010 creating and maintaining Microsoft Windows Presentation Foundation applications.",
                        IconName = "desktop_windows"
                    }
                ]
            };
        }

        public static bool SaveServicesData(string contentRootPath, ServicesModel servicesModel)
        {
            try
            {
                var servicesFilePath = GetServicesFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(servicesFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(servicesModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(servicesFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetServicesFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "Services.json");
        }
    }
}
