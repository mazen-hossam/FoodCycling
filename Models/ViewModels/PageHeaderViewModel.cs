namespace Food_Cycling.Models.ViewModels;

public class PageHeaderViewModel
{
    public string Eyebrow { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PrimaryActionText { get; set; }
    public string? PrimaryActionUrl { get; set; }
    public string? SecondaryActionText { get; set; }
    public string? SecondaryActionUrl { get; set; }
}
