using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");

        builder.HasKey(x => x.OfferID);

        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.StartTime).IsRequired();
        builder.Property(x => x.EndTime).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.RestaurantID);
        builder.HasIndex(x => new { x.RestaurantID, x.Status });

        builder.HasOne(x => x.Restaurant)
            .WithMany(x => x.Offers)
            .HasForeignKey(x => x.RestaurantID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
