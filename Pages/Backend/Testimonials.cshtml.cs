using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend
{
    public class TestimonialsModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public TestimonialsModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public Homesite.Razor.Models.TestimonialsModel Testimonials { get; set; } = new();

        [BindProperty]
        public TestimonialCardModel EditCard { get; set; } = new();

        [BindProperty]
        public int EditIndex { get; set; } = -1;

        public string? ModalToShow { get; private set; }
        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadTestimonialsData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(Testimonials.Title) || string.IsNullOrWhiteSpace(Testimonials.Caption))
            {
                ErrorMessage = "The title and caption are required.";
                LoadTestimonialsData();
                return Page();
            }

            var title = Testimonials.Title;
            var caption = Testimonials.Caption;
            var imageUrl = Testimonials.ImageURL;
            if (!LoadTestimonialsData())
            {
                return Page();
            }

            Testimonials.Title = title;
            Testimonials.Caption = caption;
            Testimonials.ImageURL = imageUrl;
            if (!TestimonialsHelper.SaveTestimonialsData(_environment.ContentRootPath, Testimonials))
            {
                ErrorMessage = "Unable to save Testimonials data.";
                return Page();
            }

            StatusMessage = "Testimonials data saved.";
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            if (!IsValidCard(EditCard))
            {
                ErrorMessage = "Complete all testimonial fields before adding the card.";
                LoadTestimonialsData();
                ModalToShow = "addTestimonialModal";
                return Page();
            }

            if (!LoadTestimonialsData())
            {
                return Page();
            }

            Testimonials.TestimonialCards.Add(EditCard);
            if (!TestimonialsHelper.SaveTestimonialsData(_environment.ContentRootPath, Testimonials))
            {
                ErrorMessage = "Unable to add the testimonial.";
                ModalToShow = "addTestimonialModal";
                return Page();
            }

            StatusMessage = "Testimonial added.";
            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            if (!IsValidCard(EditCard))
            {
                ErrorMessage = "Complete all testimonial fields before updating the card.";
                LoadTestimonialsData();
                ModalToShow = "updateTestimonialModal";
                return Page();
            }

            if (!LoadTestimonialsData())
            {
                return Page();
            }

            if (EditIndex < 0 || EditIndex >= Testimonials.TestimonialCards.Count)
            {
                ErrorMessage = "The selected testimonial could not be found.";
                return Page();
            }

            Testimonials.TestimonialCards[EditIndex] = EditCard;
            if (!TestimonialsHelper.SaveTestimonialsData(_environment.ContentRootPath, Testimonials))
            {
                ErrorMessage = "Unable to update the testimonial.";
                ModalToShow = "updateTestimonialModal";
                return Page();
            }

            StatusMessage = "Testimonial updated.";
            return Page();
        }

        public IActionResult OnPostDelete(int index)
        {
            if (!LoadTestimonialsData())
            {
                return Page();
            }

            if (index < 0 || index >= Testimonials.TestimonialCards.Count)
            {
                ErrorMessage = "The selected testimonial could not be found.";
                return Page();
            }

            Testimonials.TestimonialCards.RemoveAt(index);
            if (!TestimonialsHelper.SaveTestimonialsData(_environment.ContentRootPath, Testimonials))
            {
                ErrorMessage = "Unable to delete the testimonial.";
                return Page();
            }

            StatusMessage = "Testimonial deleted.";
            return Page();
        }

        private bool LoadTestimonialsData()
        {
            var testimonialsData = TestimonialsHelper.GetTestimonialsData(_environment.ContentRootPath);
            if (testimonialsData is null)
            {
                ErrorMessage = "Unable to load Testimonials data.";
                return false;
            }

            Testimonials = testimonialsData;
            Testimonials.TestimonialCards ??= [];
            return true;
        }

        private static bool IsValidCard(TestimonialCardModel card)
        {
            return !string.IsNullOrWhiteSpace(card.Name)
                && !string.IsNullOrWhiteSpace(card.JobTitle)
                && !string.IsNullOrWhiteSpace(card.Testimonial);
        }
    }
}
