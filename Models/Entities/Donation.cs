namespace Food_Cycling.Models.Entities;

public class Donation
{
    public int DonationID { get; set; }
    public int RestaurantID { get; set; }
    public int CharityID { get; set; }
    public int CreatedByUserID { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
    public string? Notes { get; set; }

    public Restaurant? Restaurant { get; set; }
    public Charity? Charity { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<DonationItem> DonationItems { get; set; } = new List<DonationItem>();
}
