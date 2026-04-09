namespace Food_Cycling.Models.Entities;

public class Meal
{
    public int MealID { get; set; }
    public int RestaurantID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ProductionTime { get; set; }
    public int AvailableQty { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal DiscountedPrice { get; set; }
    public DateTime AvailableUntil { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Restaurant? Restaurant { get; set; }
    public ICollection<OfferMeal> OfferMeals { get; set; } = new List<OfferMeal>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public ICollection<DonationItem> DonationItems { get; set; } = new List<DonationItem>();
}
