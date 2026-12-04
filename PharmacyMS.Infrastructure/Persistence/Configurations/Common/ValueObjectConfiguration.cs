using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Common
{
    public static class ValueObjectConfiguration
    {
        public static void ConfigureAddress(ComplexPropertyBuilder<Address> address)
        {
            address.Property(a => a.Country).HasMaxLength(100).IsRequired();
            address.Property(a => a.City).HasMaxLength(100).IsRequired();
            address.Property(a => a.Street).HasMaxLength(250).IsRequired();
            address.Property(a => a.Latitude).HasPrecision(9, 6);
            address.Property(a => a.Longitude).HasPrecision(9, 6);
        }

        public static void ConfigureContactInfo(ComplexPropertyBuilder<ContactInfo> contactInfo)
        {
            contactInfo.Property(c => c.Phone).HasMaxLength(20).IsRequired();
            contactInfo.Property(c => c.Email).HasMaxLength(256).IsRequired();
        }
    }
}