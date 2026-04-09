using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class MealConfiguration : IEntityTypeConfiguration<Meal>
{
    public void Configure(EntityTypeBuilder<Meal> builder)
    {
        builder.ToTable("Meals");

        builder.HasKey(x => x.MealID);

        builder.Property(x => x.Name).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.ProductionTime).IsRequired();
        builder.Property(x => x.AvailableQty).IsRequired();
        builder.Property(x => x.OriginalPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.DiscountedPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.AvailableUntil).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.RestaurantID);
        builder.HasIndex(x => new { x.RestaurantID, x.Status });
        builder.HasIndex(x => x.AvailableUntil);

        builder.HasOne(x => x.Restaurant)
            .WithMany(x => x.Meals)
            .HasForeignKey(x => x.RestaurantID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
