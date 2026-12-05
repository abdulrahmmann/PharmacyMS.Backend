using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Infrastructure.Persistence.Configurations.Common;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Branches
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasQueryFilter(b => b.SoftDeletedOn == null);
            builder.Property(b => b.Code).HasMaxLength(20).IsRequired();
            builder.Property(b => b.Name).HasMaxLength(200).IsRequired();
            builder.Property(b => b.Description).HasMaxLength(500);
            builder.Property(b => b.LicenseNumber).HasMaxLength(50).IsRequired();

            builder.Property(b => b.RowVersion).IsRowVersion();

            builder.ComplexProperty(b => b.Address, ValueObjectConfiguration.ConfigureAddress);
            builder.ComplexProperty(b => b.ContactInfo, ValueObjectConfiguration.ConfigureContactInfo);

            builder.HasOne(b => b.ManagerUser)
                .WithMany()
                .HasForeignKey(b => b.ManagerUserId)
                .HasConstraintName("FK_Branches_AspNetUsers_ManagerUserId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => b.Name).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
            builder.HasIndex(b => b.Code).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
            builder.HasIndex(b => b.LicenseNumber).IsUnique();
        }
    }
}