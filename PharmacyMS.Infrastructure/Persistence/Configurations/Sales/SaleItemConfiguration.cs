using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Sales.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Sales
{
    public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
    {
        public void Configure(EntityTypeBuilder<SaleItem> builder)
        {
            builder.Property(i => i.UnitPrice).HasPrecision(18, 2);
            builder.Property(i => i.UnitCost).HasPrecision(18, 4);
            builder.Property(i => i.LineTotal).HasPrecision(18, 2);

            builder.HasOne(i => i.Sale)
                .WithMany(s => s.SaleItems)
                .HasForeignKey(i => i.SaleId)
                .HasConstraintName("FK_SaleItems_Sales_SaleId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(i => i.MedicinePackaging)
                .WithMany(p => p.SaleItems)
                .HasForeignKey(i => i.MedicinePackagingId)
                .HasConstraintName("FK_SaleItems_MedicinePackagings_MedicinePackagingId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.MedicineBatch)
                .WithMany(b => b.SaleItems)
                .HasForeignKey(i => i.MedicineBatchId)
                .HasConstraintName("FK_SaleItems_MedicineBatches_MedicineBatchId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
