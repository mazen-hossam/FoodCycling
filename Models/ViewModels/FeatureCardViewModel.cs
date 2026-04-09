namespace Food_Cycling.Models.ViewModels;

public class FeatureCardViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Meta { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? ActionText { get; set; }
}
