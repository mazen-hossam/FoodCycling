using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class DonationConfiguration : IEntityTypeConfiguration<Donation>
{
    public void Configure(EntityTypeBuilder<Donation> builder)
    {
        builder.ToTable("Donations");

        builder.HasKey(x => x.DonationID);

        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(1000);

        builder.HasIndex(x => x.RestaurantID);
        builder.HasIndex(x => x.CharityID);
        builder.HasIndex(x => x.CreatedByUserID);
        builder.HasIndex(x => new { x.Status, x.CreatedAt });

        builder.HasOne(x => x.Restaurant)
            .WithMany(x => x.Donations)
            .HasForeignKey(x => x.RestaurantID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Charity)
            .WithMany(x => x.Donations)
            .HasForeignKey(x => x.CharityID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.CreatedDonations)
            .HasForeignKey(x => x.CreatedByUserID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
