namespace DynamicFormBuilder.Web.Models.ViewModels;

public class DataTableRequest
{
    public int Draw { get; set; }
    public int Start { get; set; }
    public int Length { get; set; }
    public string? SearchTerm { get; set; }
}
