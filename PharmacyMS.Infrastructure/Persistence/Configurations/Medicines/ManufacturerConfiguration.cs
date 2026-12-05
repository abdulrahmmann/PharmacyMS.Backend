using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Infrastructure.Persistence.Configurations.Common;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
    {
        public void Configure(EntityTypeBuilder<Manufacturer> builder)
        {
            builder.HasQueryFilter(m => m.SoftDeletedOn == null);
            builder.Property(m => m.Name).HasMaxLength(200).IsRequired();
            builder.Property(m => m.Description).HasMaxLength(500);

            builder.ComplexProperty(m => m.Address, ValueObjectConfiguration.ConfigureAddress);
            builder.ComplexProperty(m => m.ContactInfo, ValueObjectConfiguration.ConfigureContactInfo);

            builder.HasIndex(m => m.Name).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
        }
    }
}
