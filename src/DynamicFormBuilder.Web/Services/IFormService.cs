using System.Collections.Generic;
using System.Threading.Tasks;
using DynamicFormBuilder.Web.Models.Domain;
using DynamicFormBuilder.Web.Models.ViewModels;

namespace DynamicFormBuilder.Web.Services;

public interface IFormService
{
    Task<int> CreateFormAsync(FormBuilderRequest request);
    Task<FormModel?> GetFormAsync(int formId);
    Task<PagedResult<FormListItem>> GetFormsAsync(DataTableRequest request);
    Task<IReadOnlyList<DropdownOption>> GetDropdownOptionsAsync();
}
