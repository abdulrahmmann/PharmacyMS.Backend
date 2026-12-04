using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class MedicineBatchConfiguration : IEntityTypeConfiguration<MedicineBatch>
    {
        public void Configure(EntityTypeBuilder<MedicineBatch> builder)
        {
            builder.Property(b => b.BatchNumber).HasMaxLength(50).IsRequired();
            builder.Property(b => b.CostPerBaseUnit).HasPrecision(18, 4);

            builder.HasOne(b => b.Medicine)
                .WithMany(m => m.MedicineBatches)
                .HasForeignKey(b => b.MedicineId)
                .HasConstraintName("FK_MedicineBatches_Medicines_MedicineId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Supplier)
                .WithMany(s => s.MedicineBatches)
                .HasForeignKey(b => b.SupplierId)
                .HasConstraintName("FK_MedicineBatches_Suppliers_SupplierId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => new { b.MedicineId, b.BatchNumber }).IsUnique();
            builder.HasIndex(b => b.ExpiryDate);
        }
    }
}
