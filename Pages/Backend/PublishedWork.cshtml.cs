using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PublishedWorkDataModel = Homesite.Razor.Models.PublishedWorkModel;

namespace Homesite.Razor.Pages.Backend
{
    public class PublishedWorkModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public PublishedWorkModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public PublishedWorkDataModel PublishedWork { get; set; } = new();

        [BindProperty]
        public WorkCardModel EditCard { get; set; } = new() { ApiLink = new WorkLinkModel() };

        [BindProperty]
        public int EditIndex { get; set; } = -1;

        [BindProperty]
        public string EditCardTagsText { get; set; } = string.Empty;

        public string? ModalToShow { get; private set; }
        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadPublishedWorkData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(PublishedWork.Title) || string.IsNullOrWhiteSpace(PublishedWork.Caption))
            {
                ErrorMessage = "The title and caption are required.";
                LoadPublishedWorkData();
                return Page();
            }

            var title = PublishedWork.Title;
            var caption = PublishedWork.Caption;
            LoadPublishedWorkData();
            PublishedWork.Title = title;
            PublishedWork.Caption = caption;

            if (!PublishedWorkModelHelper.SavePublishedWorkData(_environment.ContentRootPath, PublishedWork))
            {
                ErrorMessage = "Unable to save Published Work data.";
                return Page();
            }

            StatusMessage = "Published Work data saved.";
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            ModelState.Clear();
            if (!TrySaveCard(isNew: true))
            {
                ModalToShow = "addWorkCardModal";
                return Page();
            }

            EditCard = new WorkCardModel { ApiLink = new WorkLinkModel() };
            EditCardTagsText = string.Empty;
            StatusMessage = "Work card added.";
            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            ModelState.Clear();
            if (!TrySaveCard(isNew: false))
            {
                ModalToShow = "updateWorkCardModal";
                return Page();
            }

            StatusMessage = "Work card updated.";
            return Page();
        }

        public IActionResult OnPostDelete(int index)
        {
            if (!LoadPublishedWorkData() || index < 0 || index >= PublishedWork.WorkCards.Count)
            {
                ErrorMessage = "The selected work card could not be found.";
                return Page();
            }

            PublishedWork.WorkCards.RemoveAt(index);
            if (!PublishedWorkModelHelper.SavePublishedWorkData(_environment.ContentRootPath, PublishedWork))
            {
                ErrorMessage = "Unable to delete the work card.";
                return Page();
            }

            StatusMessage = "Work card deleted.";
            return Page();
        }

        private bool TrySaveCard(bool isNew)
        {
            if (string.IsNullOrWhiteSpace(EditCard.Title))
            {
                ErrorMessage = "A work card title is required.";
                LoadPublishedWorkData();
                return false;
            }

            EditCard.Tags = EditCardTagsText
                .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            if (EditCard.ApiLink is not null && string.IsNullOrWhiteSpace(EditCard.ApiLink.Label)
                && string.IsNullOrWhiteSpace(EditCard.ApiLink.Url) && string.IsNullOrWhiteSpace(EditCard.ApiLink.ApiUrl)
                && string.IsNullOrWhiteSpace(EditCard.ApiLink.ApiTitle))
            {
                EditCard.ApiLink = null;
            }

            if (!LoadPublishedWorkData())
            {
                return false;
            }

            if (isNew)
            {
                PublishedWork.WorkCards.Add(EditCard);
            }
            else if (EditIndex >= 0 && EditIndex < PublishedWork.WorkCards.Count)
            {
                PublishedWork.WorkCards[EditIndex] = EditCard;
            }
            else
            {
                ErrorMessage = "The selected work card could not be found.";
                return false;
            }

            if (!PublishedWorkModelHelper.SavePublishedWorkData(_environment.ContentRootPath, PublishedWork))
            {
                ErrorMessage = "Unable to save the work card.";
                return false;
            }

            return true;
        }

        private bool LoadPublishedWorkData()
        {
            var publishedWorkData = PublishedWorkModelHelper.GetPublishedWorkData(_environment.ContentRootPath);
            if (publishedWorkData is null)
            {
                ErrorMessage = "Unable to load Published Work data.";
                return false;
            }

            PublishedWork = publishedWorkData;
            return true;
        }
    }
}
