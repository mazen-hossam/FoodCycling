namespace Food_Cycling.Models.Entities;

public class RecyclingRequest
{
    public int RequestID { get; set; }
    public int RestaurantID { get; set; }
    public int? CompanyID { get; set; }
    public string MaterialType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string PickupAddress { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime RequestedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Restaurant? Restaurant { get; set; }
    public RecyclingCompany? Company { get; set; }
}
