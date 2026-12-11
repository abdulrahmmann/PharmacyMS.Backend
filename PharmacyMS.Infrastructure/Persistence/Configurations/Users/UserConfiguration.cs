using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Users;
using PharmacyMS.Infrastructure.Persistence.Configurations.Common;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Users
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasQueryFilter(u => u.SoftDeletedOn == null);
            builder.Property(u => u.FullName).HasMaxLength(200).IsRequired();
            builder.Property(u => u.NationalId).HasMaxLength(20).IsRequired();
            builder.Property(u => u.ProfileImageUrl).HasMaxLength(500);

            builder.ComplexProperty(u => u.Address, ValueObjectConfiguration.ConfigureAddress);

            builder.HasIndex(u => u.NationalId).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");

            builder.HasOne(u => u.UserType)
                .WithMany(t => t.Users)
                .HasForeignKey(u => u.UserTypeId)
                .HasConstraintName("FK_AspNetUsers_UserTypes_UserTypeId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.Branch)
                .WithMany(b => b.Users)
                .HasForeignKey(u => u.BranchId)
                .HasConstraintName("FK_AspNetUsers_Branches_BranchId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
