using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class RestaurantDocumentConfiguration : IEntityTypeConfiguration<RestaurantDocument>
{
    public void Configure(EntityTypeBuilder<RestaurantDocument> builder)
    {
        builder.ToTable("RestaurantDocuments");

        builder.HasKey(x => x.DocumentID);

        builder.Property(x => x.DocumentType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.FileURL).HasMaxLength(500).IsRequired();
        builder.Property(x => x.UploadedAt).IsRequired();
        builder.Property(x => x.VerificationStatus).HasMaxLength(50).IsRequired();

        builder.HasIndex(x => x.RestaurantID);
        builder.HasIndex(x => new { x.RestaurantID, x.DocumentType });

        builder.HasOne(x => x.Restaurant)
            .WithMany(x => x.RestaurantDocuments)
            .HasForeignKey(x => x.RestaurantID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
