namespace Food_Cycling.Models.ViewModels;

public class FormPageViewModel
{
    public PageHeaderViewModel Header { get; set; } = new();
    public IList<FormSectionViewModel> Sections { get; set; } = new List<FormSectionViewModel>();
    public string SubmitText { get; set; } = "Save";
    public string CancelUrl { get; set; } = "/";
}
