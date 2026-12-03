using Homesite.Razor.Helpers;
using Homesite.Razor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Homesite.Razor.Pages.Backend
{
    public class ServicesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ServicesModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public Homesite.Razor.Models.ServicesModel Services { get; set; } = new();

        [BindProperty]
        public ServiceItem EditItem { get; set; } = new();

        [BindProperty]
        public int EditIndex { get; set; } = -1;

        public string? ModalToShow { get; private set; }
        public string? StatusMessage { get; private set; }
        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            LoadServicesData();
        }

        public IActionResult OnPostSave()
        {
            if (string.IsNullOrWhiteSpace(Services.Title) || string.IsNullOrWhiteSpace(Services.Caption))
            {
                ErrorMessage = "The title and caption are required.";
                LoadServicesData();
                return Page();
            }

            var title = Services.Title;
            var caption = Services.Caption;
            if (!LoadServicesData())
            {
                return Page();
            }

            Services.Title = title;
            Services.Caption = caption;
            if (!ServicesHelper.SaveServicesData(_environment.ContentRootPath, Services))
            {
                ErrorMessage = "Unable to save Services data.";
                return Page();
            }

            StatusMessage = "Services data saved.";
            return Page();
        }

        public IActionResult OnPostAdd()
        {
            if (string.IsNullOrWhiteSpace(EditItem.Title) || string.IsNullOrWhiteSpace(EditItem.Caption))
            {
                ErrorMessage = "A service title and caption are required.";
                LoadServicesData();
                ModalToShow = "addServiceModal";
                return Page();
            }

            if (!LoadServicesData())
            {
                return Page();
            }

            Services.ServiceItems = Services.ServiceItems.Append(EditItem).ToList();
            if (!ServicesHelper.SaveServicesData(_environment.ContentRootPath, Services))
            {
                ErrorMessage = "Unable to add the service.";
                ModalToShow = "addServiceModal";
                return Page();
            }

            StatusMessage = "Service added.";
            return Page();
        }

        public IActionResult OnPostUpdate()
        {
            if (string.IsNullOrWhiteSpace(EditItem.Title) || string.IsNullOrWhiteSpace(EditItem.Caption))
            {
                ErrorMessage = "A service title and caption are required.";
                LoadServicesData();
                ModalToShow = "updateServiceModal";
                return Page();
            }

            if (!LoadServicesData())
            {
                return Page();
            }

            var serviceItems = Services.ServiceItems.ToList();
            if (EditIndex < 0 || EditIndex >= serviceItems.Count)
            {
                ErrorMessage = "The selected service could not be found.";
                return Page();
            }

            serviceItems[EditIndex] = EditItem;
            Services.ServiceItems = serviceItems;
            if (!ServicesHelper.SaveServicesData(_environment.ContentRootPath, Services))
            {
                ErrorMessage = "Unable to update the service.";
                ModalToShow = "updateServiceModal";
                return Page();
            }

            StatusMessage = "Service updated.";
            return Page();
        }

        public IActionResult OnPostDelete(int index)
        {
            if (!LoadServicesData())
            {
                return Page();
            }

            var serviceItems = Services.ServiceItems.ToList();
            if (index < 0 || index >= serviceItems.Count)
            {
                ErrorMessage = "The selected service could not be found.";
                return Page();
            }

            serviceItems.RemoveAt(index);
            Services.ServiceItems = serviceItems;
            if (!ServicesHelper.SaveServicesData(_environment.ContentRootPath, Services))
            {
                ErrorMessage = "Unable to delete the service.";
                return Page();
            }

            StatusMessage = "Service deleted.";
            return Page();
        }

        private bool LoadServicesData()
        {
            var servicesData = ServicesHelper.GetServicesData(_environment.ContentRootPath);
            if (servicesData is null)
            {
                ErrorMessage = "Unable to load Services data.";
                return false;
            }

            Services = servicesData;
            Services.ServiceItems ??= [];
            return true;
        }
    }
}
