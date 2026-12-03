namespace Homesite.Razor.Models
{
    public class TestimonialsModel
    {
        public string Title { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public string ImageURL { get; set; } = string.Empty;
        public List<TestimonialCardModel> TestimonialCards { get; set; } = new List<TestimonialCardModel>();
    }

    public class TestimonialCardModel
    {
        public string Name { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Testimonial { get; set; } = string.Empty;
    }
}
