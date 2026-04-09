namespace Food_Cycling.Models.Entities;

public class Offer
{
    public int OfferID { get; set; }
    public int RestaurantID { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Restaurant? Restaurant { get; set; }
    public ICollection<OfferMeal> OfferMeals { get; set; } = new List<OfferMeal>();
}
