using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Inventories;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Inventories
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.Property(b => b.RowVersion).IsRowVersion();

            builder.HasOne(i => i.Branch)
                .WithMany(b => b.Inventories)
                .HasForeignKey(i => i.BranchId)
                .HasConstraintName("FK_Inventories_Branches_BranchId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.MedicineBatch)
                .WithMany(b => b.Inventories)
                .HasForeignKey(i => i.MedicineBatchId)
                .HasConstraintName("FK_Inventories_MedicineBatches_MedicineBatchId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => new { i.BranchId, i.MedicineBatchId }).IsUnique();
        }
    }
}