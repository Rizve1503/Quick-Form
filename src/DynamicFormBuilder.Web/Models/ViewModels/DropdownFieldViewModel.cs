using System;
using System.Collections.Generic;
using DynamicFormBuilder.Web.Models.Domain;

namespace DynamicFormBuilder.Web.Models.ViewModels;

public class DropdownFieldViewModel
{
    public string FieldClientId { get; set; } = $"field-{Guid.NewGuid():N}";
    public string Label { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int? SelectedOptionId { get; set; }
    public IEnumerable<DropdownOption> Options { get; set; } = new List<DropdownOption>();
    public bool ReadOnly { get; set; }
    public string PlaceholderLabel { get; set; } = "Select label";
}
