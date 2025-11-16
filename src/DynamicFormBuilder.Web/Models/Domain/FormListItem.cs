using System;

namespace DynamicFormBuilder.Web.Models.Domain;

public class FormListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
}
