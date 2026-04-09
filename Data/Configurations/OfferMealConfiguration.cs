using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class OfferMealConfiguration : IEntityTypeConfiguration<OfferMeal>
{
    public void Configure(EntityTypeBuilder<OfferMeal> builder)
    {
        builder.ToTable("OfferMeals");

        builder.HasKey(x => new { x.OfferID, x.MealID });

        builder.HasIndex(x => x.MealID);

        builder.HasOne(x => x.Offer)
            .WithMany(x => x.OfferMeals)
            .HasForeignKey(x => x.OfferID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Meal)
            .WithMany(x => x.OfferMeals)
            .HasForeignKey(x => x.MealID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
