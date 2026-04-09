namespace Food_Cycling.Models.ViewModels;

public class NavigationItemViewModel
{
    public string Text { get; set; } = string.Empty;
    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = "Index";
    public string Icon { get; set; } = string.Empty;
}
