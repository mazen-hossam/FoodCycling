namespace Food_Cycling.Models.Entities;

public class DonationItem
{
    public int DonationItemID { get; set; }
    public int DonationID { get; set; }
    public int MealID { get; set; }
    public int Quantity { get; set; }

    public Donation? Donation { get; set; }
    public Meal? Meal { get; set; }
}
