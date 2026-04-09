namespace Food_Cycling.Models.Entities;

public class Restaurant
{
    public int RestaurantID { get; set; }
    public int OwnerUserID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User? OwnerUser { get; set; }
    public ICollection<RestaurantDocument> RestaurantDocuments { get; set; } = new List<RestaurantDocument>();
    public ICollection<Meal> Meals { get; set; } = new List<Meal>();
    public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    public ICollection<RecyclingRequest> RecyclingRequests { get; set; } = new List<RecyclingRequest>();
}
