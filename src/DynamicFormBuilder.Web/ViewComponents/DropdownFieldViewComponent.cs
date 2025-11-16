using DynamicFormBuilder.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DynamicFormBuilder.Web.ViewComponents;

public class DropdownFieldViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(DropdownFieldViewModel model)
    {
        return View(model);
    }
}
