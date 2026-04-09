namespace Food_Cycling.Models.ViewModels;

public class DetailsPageViewModel
{
    public PageHeaderViewModel Header { get; set; } = new();
    public IList<SummaryCardViewModel> SummaryCards { get; set; } = new List<SummaryCardViewModel>();
    public IList<DetailSectionViewModel> Sections { get; set; } = new List<DetailSectionViewModel>();
    public EmptyStateViewModel? SecondaryEmptyState { get; set; }
}
