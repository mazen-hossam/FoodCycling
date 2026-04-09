namespace Food_Cycling.Models.ViewModels;

public class UserOrdersPageViewModel
{
    public PageHeaderViewModel Header { get; set; } = new();
    public IList<SummaryCardViewModel> SummaryCards { get; set; } = new List<SummaryCardViewModel>();
    public IList<DetailSectionViewModel> OrderCards { get; set; } = new List<DetailSectionViewModel>();
}
