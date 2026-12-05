using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Users.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Users
{
    public class UserTypeConfiguration : IEntityTypeConfiguration<UserType>
    {
        public void Configure(EntityTypeBuilder<UserType> builder)
        {
            builder.HasQueryFilter(t => t.SoftDeletedOn == null);
            builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
            builder.Property(t => t.Description).HasMaxLength(500);
            builder.Property(t => t.ImageUrl).HasMaxLength(500);

            builder.HasIndex(t => t.Name).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
        }
    }
}
