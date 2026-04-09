namespace Food_Cycling.Models.ViewModels;

public class OfferCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Restaurant { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OriginalPrice { get; set; } = string.Empty;
    public string DiscountedPrice { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
    public string DeliveryMode { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string StatusTone { get; set; } = "success";
}
