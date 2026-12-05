using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Suppliers;
using PharmacyMS.Infrastructure.Persistence.Configurations.Common;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Suppliers
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasQueryFilter(s => s.SoftDeletedOn == null);
            builder.Property(s => s.Name).HasMaxLength(200).IsRequired();
            builder.Property(s => s.Description).HasMaxLength(500);
            builder.Property(s => s.ContactPerson).HasMaxLength(200);
            builder.Property(s => s.TaxNumber).HasMaxLength(50);

            builder.ComplexProperty(s => s.Address, ValueObjectConfiguration.ConfigureAddress);
            builder.ComplexProperty(s => s.ContactInfo, ValueObjectConfiguration.ConfigureContactInfo);

            builder.HasIndex(s => s.Name).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
            builder.HasIndex(s => s.TaxNumber).IsUnique();
        }
    }
}
