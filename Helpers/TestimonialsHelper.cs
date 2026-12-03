using System.Text.Json;
using Homesite.Razor.Models;

namespace Homesite.Razor.Helpers
{
    public static class TestimonialsHelper
    {
        public static TestimonialsModel? GetTestimonialsData(string contentRootPath)
        {
            var testimonialsFilePath = GetTestimonialsFilePath(contentRootPath);
            try
            {
                if (!File.Exists(testimonialsFilePath))
                {
                    var defaultTestimonialsData = GetDefaultTestimonialsData();
                    return SaveTestimonialsData(contentRootPath, defaultTestimonialsData) ? defaultTestimonialsData : null;
                }

                var json = File.ReadAllText(testimonialsFilePath);
                return string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonSerializer.Deserialize<TestimonialsModel>(json);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static TestimonialsModel GetDefaultTestimonialsData()
        {
            return new TestimonialsModel
            {
                Title = "Testimonials and Comments",
                Caption = "What clients and colleagues have to say about working with me.",
                ImageURL = "https://images.unsplash.com/photo-1600880292203-757bb62b4baf?q=80&w=2400&auto=format&fit=crop",
                TestimonialCards =
                [
                    new TestimonialCardModel
                    {
                        Name = "Nina Mack",
                        JobTitle = "Managing Director, Worship Digital Limited",
                        Testimonial = "He showed excellent technical ability with Microsoft .NET technologies and a good understanding of the project requirements. He delivered the projects in the agreed timescale and was easy to work with throughout."
                    },
                    new TestimonialCardModel
                    {
                        Name = "Kenneth Kiiza",
                        JobTitle = "Senior Developer",
                        Testimonial = "Great person to work with. Very precise and quite helpful in the Mercato Development. We bounce ideas off each other. Pleasure to work with."
                    },
                    new TestimonialCardModel
                    {
                        Name = "Sarah Johnson",
                        JobTitle = "Project Manager, Next PLC",
                        Testimonial = "Baxter consistently delivered high-quality code and innovative solutions to complex problems. His expertise in Microsoft technologies was invaluable to our project success. I would highly recommend him for any software development role."
                    }
                ]
            };
        }

        public static bool SaveTestimonialsData(string contentRootPath, TestimonialsModel testimonialsModel)
        {
            try
            {
                var testimonialsFilePath = GetTestimonialsFilePath(contentRootPath);
                var directoryPath = Path.GetDirectoryName(testimonialsFilePath);
                if (directoryPath is not null)
                {
                    Directory.CreateDirectory(directoryPath);
                }

                var json = JsonSerializer.Serialize(testimonialsModel, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(testimonialsFilePath, json);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string GetTestimonialsFilePath(string contentRootPath)
        {
            return Path.Combine(contentRootPath, "DataFiles", "Testimonials.json");
        }
    }
}
