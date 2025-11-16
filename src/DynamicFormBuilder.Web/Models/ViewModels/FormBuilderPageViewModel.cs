using System.Collections.Generic;
using DynamicFormBuilder.Web.Models.Domain;

namespace DynamicFormBuilder.Web.Models.ViewModels;

public class FormBuilderPageViewModel
{
    public IEnumerable<DropdownOption> Options { get; set; } = new List<DropdownOption>();
    public DropdownFieldViewModel InitialField { get; set; } = new();
}
