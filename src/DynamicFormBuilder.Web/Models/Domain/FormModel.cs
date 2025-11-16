using System;
using System.Collections.Generic;

namespace DynamicFormBuilder.Web.Models.Domain;

public class FormModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public IList<FormFieldModel> Fields { get; set; } = new List<FormFieldModel>();
}
