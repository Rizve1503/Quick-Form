using System.ComponentModel.DataAnnotations;

namespace DynamicFormBuilder.Web.Models.ViewModels;

public class DropdownFieldRequest
{
    [Required]
    [StringLength(200)]
    public string Label { get; set; } = string.Empty;

    public bool IsRequired { get; set; }

    [Required]
    public int? SelectedOptionId { get; set; }
}
