namespace Food_Cycling.Models.ViewModels;

public class ListPageViewModel
{
    public PageHeaderViewModel Header { get; set; } = new();
    public IList<SummaryCardViewModel> SummaryCards { get; set; } = new List<SummaryCardViewModel>();
    public TableViewModel Table { get; set; } = new();
}
