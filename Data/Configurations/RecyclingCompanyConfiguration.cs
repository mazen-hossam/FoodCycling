using Food_Cycling.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food_Cycling.Data.Configurations;

public class RecyclingCompanyConfiguration : IEntityTypeConfiguration<RecyclingCompany>
{
    public void Configure(EntityTypeBuilder<RecyclingCompany> builder)
    {
        builder.ToTable("RecyclingCompanies");

        builder.HasKey(x => x.CompanyID);

        builder.Property(x => x.Name).HasMaxLength(180).IsRequired();
        builder.Property(x => x.ContactName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ContactPhone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Specialization).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();

        builder.HasIndex(x => new { x.Name, x.Status });
    }
}
