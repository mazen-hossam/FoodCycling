using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class RestaurantConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("Restaurants");

        builder.HasKey(x => x.RestaurantID);

        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Address).HasMaxLength(400).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.OwnerUserID);
        builder.HasIndex(x => new { x.Status, x.CreatedAt });

        builder.HasOne(x => x.OwnerUser)
            .WithMany(x => x.Restaurants)
            .HasForeignKey(x => x.OwnerUserID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
