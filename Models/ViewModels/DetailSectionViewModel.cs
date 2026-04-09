namespace Food_Cycling.Models.ViewModels;

public class DetailSectionViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IList<DetailItemViewModel> Items { get; set; } = new List<DetailItemViewModel>();
}
