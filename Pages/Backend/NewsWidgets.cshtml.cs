using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend
{
    public class NewsWidgetsModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public NewsWidgetsModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public Homesite.Razor.Models.NewsWidgetsModel NewsWidgets { get; set; } = new();

        [BindProperty]
        public NewsWidgetItems EditItem { get; set; } = new();

        [BindProperty]
        public int EditIndex { get; set; } = -1;

        public string? ModalToShow { get; private set; }
        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadNewsWidgetsData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(NewsWidgets.Title) || string.IsNullOrWhiteSpace(NewsWidgets.Caption))
            {
                ErrorMessage = "The title and caption are required.";
                LoadNewsWidgetsData();
                return Page();
            }

            var title = NewsWidgets.Title;
            var caption = NewsWidgets.Caption;
            if (!LoadNewsWidgetsData())
            {
                return Page();
            }

            NewsWidgets.Title = title;
            NewsWidgets.Caption = caption;
            if (!NewsWidgetsHelper.SaveNewsWidgetsData(_environment.ContentRootPath, NewsWidgets))
            {
                ErrorMessage = "Unable to save News Widgets data.";
                return Page();
            }

            StatusMessage = "News Widgets data saved.";
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            if (string.IsNullOrWhiteSpace(EditItem.Title) || string.IsNullOrWhiteSpace(EditItem.iFrameURL))
            {
                ErrorMessage = "A widget title and iframe URL are required.";
                LoadNewsWidgetsData();
                ModalToShow = "addNewsWidgetModal";
                return Page();
            }

            if (!LoadNewsWidgetsData())
            {
                return Page();
            }

            NewsWidgets.NewsWidgetItems = NewsWidgets.NewsWidgetItems.Append(EditItem).ToList();
            if (!NewsWidgetsHelper.SaveNewsWidgetsData(_environment.ContentRootPath, NewsWidgets))
            {
                ErrorMessage = "Unable to add the news widget.";
                ModalToShow = "addNewsWidgetModal";
                return Page();
            }

            StatusMessage = "News widget added.";
            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            if (string.IsNullOrWhiteSpace(EditItem.Title) || string.IsNullOrWhiteSpace(EditItem.iFrameURL))
            {
                ErrorMessage = "A widget title and iframe URL are required.";
                LoadNewsWidgetsData();
                ModalToShow = "updateNewsWidgetModal";
                return Page();
            }

            if (!LoadNewsWidgetsData())
            {
                return Page();
            }

            var items = NewsWidgets.NewsWidgetItems.ToList();
            if (EditIndex < 0 || EditIndex >= items.Count)
            {
                ErrorMessage = "The selected news widget could not be found.";
                return Page();
            }

            items[EditIndex] = EditItem;
            NewsWidgets.NewsWidgetItems = items;
            if (!NewsWidgetsHelper.SaveNewsWidgetsData(_environment.ContentRootPath, NewsWidgets))
            {
                ErrorMessage = "Unable to update the news widget.";
                ModalToShow = "updateNewsWidgetModal";
                return Page();
            }

            StatusMessage = "News widget updated.";
            return Page();
        }

        public IActionResult OnPostDelete(int index)
        {
            if (!LoadNewsWidgetsData())
            {
                return Page();
            }

            var items = NewsWidgets.NewsWidgetItems.ToList();
            if (index < 0 || index >= items.Count)
            {
                ErrorMessage = "The selected news widget could not be found.";
                return Page();
            }

            items.RemoveAt(index);
            NewsWidgets.NewsWidgetItems = items;
            if (!NewsWidgetsHelper.SaveNewsWidgetsData(_environment.ContentRootPath, NewsWidgets))
            {
                ErrorMessage = "Unable to delete the news widget.";
                return Page();
            }

            StatusMessage = "News widget deleted.";
            return Page();
        }

        private bool LoadNewsWidgetsData()
        {
            var newsWidgetsData = NewsWidgetsHelper.GetNewsWidgetsData(_environment.ContentRootPath);
            if (newsWidgetsData is null)
            {
                ErrorMessage = "Unable to load News Widgets data.";
                return false;
            }

            NewsWidgets = newsWidgetsData;
            NewsWidgets.NewsWidgetItems ??= [];
            return true;
        }
    }
}
