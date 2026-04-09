using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class DonationItemConfiguration : IEntityTypeConfiguration<DonationItem>
{
    public void Configure(EntityTypeBuilder<DonationItem> builder)
    {
        builder.ToTable("DonationItems");

        builder.HasKey(x => x.DonationItemID);

        builder.Property(x => x.Quantity).IsRequired();

        builder.HasIndex(x => x.DonationID);
        builder.HasIndex(x => x.MealID);

        builder.HasOne(x => x.Donation)
            .WithMany(x => x.DonationItems)
            .HasForeignKey(x => x.DonationID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Meal)
            .WithMany(x => x.DonationItems)
            .HasForeignKey(x => x.MealID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
