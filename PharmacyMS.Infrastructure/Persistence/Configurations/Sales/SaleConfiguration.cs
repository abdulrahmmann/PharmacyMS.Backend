using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Sales;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Sales
{
    public class SaleConfiguration : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.Property(s => s.Number).HasMaxLength(50).IsRequired();
            builder.Property(s => s.TotalAmount).HasPrecision(18, 2);
            builder.Property(s => s.Notes).HasMaxLength(1000);
            builder.Property(s => s.VoidReason).HasMaxLength(500);

            builder.HasOne(s => s.Branch)
                .WithMany(b => b.Sales)
                .HasForeignKey(s => s.BranchId)
                .HasConstraintName("FK_Sales_Branches_BranchId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.SoldByUser)
                .WithMany()
                .HasForeignKey(s => s.SoldByUserId)
                .HasConstraintName("FK_Sales_AspNetUsers_SoldByUserId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.VoidedByUser)
                .WithMany()
                .HasForeignKey(s => s.VoidedByUserId)
                .HasConstraintName("FK_Sales_AspNetUsers_VoidedByUserId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => s.Number).IsUnique();
            builder.HasIndex(s => new { s.BranchId, s.SoldAt });
        }
    }
}
