using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Inventories.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Inventories
{
    public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
    {
        public void Configure(EntityTypeBuilder<StockMovement> builder)
        {
            builder.Property(m => m.UnitCost).HasPrecision(18, 4);
            builder.Property(m => m.ReferenceNumber).HasMaxLength(50).IsRequired();
            builder.Property(m => m.Notes).HasMaxLength(1000);

            builder.HasOne(m => m.Branch)
                .WithMany(b => b.StockMovements)
                .HasForeignKey(m => m.BranchId)
                .HasConstraintName("FK_StockMovements_Branches_BranchId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.MedicineBatch)
                .WithMany(b => b.StockMovements)
                .HasForeignKey(m => m.MedicineBatchId)
                .HasConstraintName("FK_StockMovements_MedicineBatches_MedicineBatchId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Supplier)
                .WithMany(s => s.StockMovements)
                .HasForeignKey(m => m.SupplierId)
                .HasConstraintName("FK_StockMovements_Suppliers_SupplierId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(m => new { m.BranchId, m.MedicineBatchId });
            builder.HasIndex(m => m.ReferenceNumber);
            builder.HasIndex(m => m.CreatedOn);
        }
    }
}