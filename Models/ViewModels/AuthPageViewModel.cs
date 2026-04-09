namespace Food_Cycling.Models.ViewModels;

public class AuthPageViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string SubmitText { get; set; } = string.Empty;
    public IList<FormFieldViewModel> Fields { get; set; } = new List<FormFieldViewModel>();
    public IList<FeatureCardViewModel> Benefits { get; set; } = new List<FeatureCardViewModel>();
}
