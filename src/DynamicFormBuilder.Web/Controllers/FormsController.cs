using System;
using System.Threading.Tasks;
using DynamicFormBuilder.Web.Models.ViewModels;
using DynamicFormBuilder.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicFormBuilder.Web.Controllers;

public class FormsController : Controller
{
    private readonly IFormService _formService;

    public FormsController(IFormService formService)
    {
        _formService = formService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var options = await _formService.GetDropdownOptionsAsync();
        var pageModel = new FormBuilderPageViewModel
        {
            Options = options,
            InitialField = new DropdownFieldViewModel
            {
                FieldClientId = $"field-{Guid.NewGuid():N}",
                Options = options,
                PlaceholderLabel = "Dropdown label",
                ReadOnly = false
            }
        };

        return View(pageModel);
    }

    [HttpGet]
    public IActionResult Manage()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Preview(int id)
    {
        var form = await _formService.GetFormAsync(id);
        if (form is null)
        {
            return NotFound();
        }

        var options = await _formService.GetDropdownOptionsAsync();
        var viewModel = new FormPreviewViewModel
        {
            Form = form,
            Options = options
        };
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> FieldTemplate()
    {
        var options = await _formService.GetDropdownOptionsAsync();
        var field = new DropdownFieldViewModel
        {
            FieldClientId = $"field-{Guid.NewGuid():N}",
            Options = options,
            PlaceholderLabel = "Dropdown label",
            ReadOnly = false
        };

        return ViewComponent("DropdownField", field);
    }
}
