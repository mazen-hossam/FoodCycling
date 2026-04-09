namespace Food_Cycling.Models.ViewModels;

public class PublicHomeViewModel
{
    public PublicHeroViewModel Hero { get; set; } = new();
    public IList<SummaryCardViewModel> SummaryCards { get; set; } = new List<SummaryCardViewModel>();
    public IList<OfferCardViewModel> FeaturedOffers { get; set; } = new List<OfferCardViewModel>();
    public IList<FeatureCardViewModel> Features { get; set; } = new List<FeatureCardViewModel>();
}
