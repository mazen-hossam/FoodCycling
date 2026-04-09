using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class RecyclingRequestConfiguration : IEntityTypeConfiguration<RecyclingRequest>
{
    public void Configure(EntityTypeBuilder<RecyclingRequest> builder)
    {
        builder.ToTable("RecyclingRequests");

        builder.HasKey(x => x.RequestID);

        builder.Property(x => x.MaterialType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Quantity).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.PickupAddress).HasMaxLength(400).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.RequestedAt).IsRequired();

        builder.HasIndex(x => x.RestaurantID);
        builder.HasIndex(x => x.CompanyID);
        builder.HasIndex(x => new { x.Status, x.RequestedAt });

        builder.HasOne(x => x.Restaurant)
            .WithMany(x => x.RecyclingRequests)
            .HasForeignKey(x => x.RestaurantID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Company)
            .WithMany(x => x.RecyclingRequests)
            .HasForeignKey(x => x.CompanyID)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
