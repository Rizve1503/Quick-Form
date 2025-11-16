using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DynamicFormBuilder.Web.Models.ViewModels;

public class FormBuilderRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [MinLength(1, ErrorMessage = "Add at least one dropdown field.")]
    public IList<DropdownFieldRequest> Fields { get; set; } = new List<DropdownFieldRequest>();
}
