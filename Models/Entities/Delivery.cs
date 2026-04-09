namespace Food_Cycling.Models.Entities;

public class Delivery
{
    public int DeliveryID { get; set; }
    public int OrderID { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string DeliveryStatus { get; set; } = string.Empty;
    public DateTime? DeliveredAt { get; set; }

    public Order? Order { get; set; }
}
