namespace Food_Cycling.Models.ViewModels;

public class FormSectionViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IList<FormFieldViewModel> Fields { get; set; } = new List<FormFieldViewModel>();
}
