namespace Food_Cycling.Models.ViewModels;

public class TableRowViewModel
{
    public IList<string> Cells { get; set; } = new List<string>();
    public StatusBadgeViewModel? Status { get; set; }
    public IList<TableActionViewModel> Actions { get; set; } = new List<TableActionViewModel>();
}
