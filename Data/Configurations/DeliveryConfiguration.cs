using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("Deliveries");

        builder.HasKey(x => x.DeliveryID);

        builder.Property(x => x.DeliveryAddress).HasMaxLength(400).IsRequired();
        builder.Property(x => x.DeliveryStatus).HasMaxLength(50).IsRequired();

        builder.HasIndex(x => x.OrderID).IsUnique();

        builder.HasOne(x => x.Order)
            .WithOne(x => x.Delivery)
            .HasForeignKey<Delivery>(x => x.OrderID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
