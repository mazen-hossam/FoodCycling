namespace Food_Cycling.Models.ViewModels;

public class TableViewModel
{
    public IList<string> Columns { get; set; } = new List<string>();
    public IList<TableRowViewModel> Rows { get; set; } = new List<TableRowViewModel>();
    public EmptyStateViewModel EmptyState { get; set; } = new();
}
