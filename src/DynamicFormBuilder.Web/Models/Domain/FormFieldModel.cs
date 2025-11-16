namespace DynamicFormBuilder.Web.Models.Domain;

public class FormFieldModel
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool IsRequired { get; set; }
    public int? SelectedOptionId { get; set; }
    public DropdownOption? SelectedOption { get; set; }
    public int DisplayOrder { get; set; }
}
