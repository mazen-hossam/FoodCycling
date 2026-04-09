namespace Food_Cycling.Models.ViewModels;

public class PublicOfferDetailsViewModel
{
    public PageHeaderViewModel Header { get; set; } = new();
    public IList<SummaryCardViewModel> SummaryCards { get; set; } = new List<SummaryCardViewModel>();
    public IList<DetailSectionViewModel> Sections { get; set; } = new List<DetailSectionViewModel>();
    public IList<FeatureCardViewModel> RelatedOffers { get; set; } = new List<FeatureCardViewModel>();
}
