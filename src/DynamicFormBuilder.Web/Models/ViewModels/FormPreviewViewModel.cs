using System.Collections.Generic;
using DynamicFormBuilder.Web.Models.Domain;

namespace DynamicFormBuilder.Web.Models.ViewModels;

public class FormPreviewViewModel
{
    public FormModel Form { get; set; } = new();
    public IEnumerable<DropdownOption> Options { get; set; } = new List<DropdownOption>();
}
