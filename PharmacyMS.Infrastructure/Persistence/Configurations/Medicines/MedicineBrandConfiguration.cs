using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class MedicineBrandConfiguration : IEntityTypeConfiguration<MedicineBrand>
    {
        public void Configure(EntityTypeBuilder<MedicineBrand> builder)
        {
            builder.HasQueryFilter(e => e.SoftDeletedOn == null);
            builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
            builder.Property(e => e.Description).HasMaxLength(500);
            builder.Property(e => e.ImageUrl).HasMaxLength(500);

            builder.HasIndex(e => e.Name).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
        }
    }
}
