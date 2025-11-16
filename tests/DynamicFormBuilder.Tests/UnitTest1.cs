using System.Linq;
using System.Threading.Tasks;
using DynamicFormBuilder.Web.Models.ViewModels;
using DynamicFormBuilder.Web.Services;
using Xunit;

namespace DynamicFormBuilder.Tests;

public class FormServiceTests : IClassFixture<DatabaseFixture>
{
    private readonly FormService _service;

    public FormServiceTests(DatabaseFixture fixture)
    {
        _service = new FormService(fixture.Configuration);
    }

    [Fact]
    public async Task FormCreation_SavesAndLoadsPreviewData()
    {
        var request = new FormBuilderRequest
        {
            Title = "QA Form",
            Fields =
            {
                new DropdownFieldRequest { Label = "Primary Option", IsRequired = true, SelectedOptionId = 1 },
                new DropdownFieldRequest { Label = "Secondary Option", IsRequired = false, SelectedOptionId = 2 }
            }
        };

        var id = await _service.CreateFormAsync(request);
        var form = await _service.GetFormAsync(id);

        Assert.NotNull(form);
        Assert.Equal(request.Title, form!.Title);
        Assert.Equal(2, form.Fields.Count);
        Assert.True(form.Fields.First().IsRequired);
    }

    [Fact]
    public async Task DropdownOptions_AreSeeded()
    {
        var options = await _service.GetDropdownOptionsAsync();
        Assert.True(options.Count >= 5);
    }

    [Fact]
    public async Task DataTable_ReturnsServerSidePagination()
    {
        var request = new DataTableRequest
        {
            Draw = 1,
            Start = 0,
            Length = 10,
            SearchTerm = null
        };

        var result = await _service.GetFormsAsync(request);
        Assert.True(result.TotalCount >= result.FilteredCount);
        Assert.NotNull(result.Items);
    }
}
