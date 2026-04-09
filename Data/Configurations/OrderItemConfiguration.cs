using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(x => x.OrderItemID);

        builder.Property(x => x.Quantity).IsRequired();
        builder.Property(x => x.UnitPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.LineTotal).HasPrecision(18, 2).IsRequired();

        builder.HasIndex(x => x.OrderID);
        builder.HasIndex(x => x.MealID);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.OrderID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Meal)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.MealID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
