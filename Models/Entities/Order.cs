namespace Food_Cycling.Models.Entities;

public class Order
{
    public int OrderID { get; set; }
    public int UserID { get; set; }
    public int RestaurantID { get; set; }
    public string OrderType { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public User? User { get; set; }
    public Restaurant? Restaurant { get; set; }
    public Delivery? Delivery { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
