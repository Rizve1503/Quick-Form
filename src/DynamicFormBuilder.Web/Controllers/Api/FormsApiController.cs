using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DynamicFormBuilder.Web.Controllers;
using DynamicFormBuilder.Web.Models.Domain;
using DynamicFormBuilder.Web.Models.ViewModels;
using DynamicFormBuilder.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicFormBuilder.Web.Controllers.Api;

[ApiController]
[Route("api/forms")]
public class FormsApiController : ControllerBase
{
    private readonly IFormService _formService;

    public FormsApiController(IFormService formService)
    {
        _formService = formService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] FormBuilderRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        request.Fields ??= new List<DropdownFieldRequest>();
        request.Title = request.Title.Trim();
        request.Fields = request.Fields
            .Where(f => !string.IsNullOrWhiteSpace(f.Label) && f.SelectedOptionId.HasValue)
            .Select(f => new DropdownFieldRequest
            {
                Label = f.Label.Trim(),
                IsRequired = f.IsRequired,
                SelectedOptionId = f.SelectedOptionId
            })
            .ToList();

        if (request.Fields.Count == 0)
        {
            ModelState.AddModelError("Fields", "At least one valid dropdown is required.");
            return ValidationProblem(ModelState);
        }

        var formId = await _formService.CreateFormAsync(request);
        return CreatedAtAction(nameof(FormsController.Preview), "Forms", new { id = formId }, new { formId });
    }

    [HttpGet("list")]
    public async Task<IActionResult> List()
    {
        var draw = int.TryParse(Request.Query["draw"], out var parsedDraw) ? parsedDraw : 1;
        var start = int.TryParse(Request.Query["start"], out var parsedStart) ? parsedStart : 0;
        var length = int.TryParse(Request.Query["length"], out var parsedLength) ? parsedLength : 10;
        var searchValue = Request.Query["search[value]"];

        var dataRequest = new DataTableRequest
        {
            Draw = draw,
            Start = start,
            Length = length,
            SearchTerm = searchValue
        };

        var result = await _formService.GetFormsAsync(dataRequest);
        var response = new DataTableResponse<FormListItem>
        {
            Draw = draw,
            RecordsTotal = result.TotalCount,
            RecordsFiltered = result.FilteredCount,
            Data = result.Items
        };

        return Ok(response);
    }

    [HttpGet("options")]
    public async Task<IActionResult> Options()
    {
        var options = await _formService.GetDropdownOptionsAsync();
        return Ok(options);
    }
}
