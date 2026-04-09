namespace Food_Cycling.Models.Entities;

public class OfferMeal
{
    public int OfferID { get; set; }
    public int MealID { get; set; }

    public Offer? Offer { get; set; }
    public Meal? Meal { get; set; }
}
