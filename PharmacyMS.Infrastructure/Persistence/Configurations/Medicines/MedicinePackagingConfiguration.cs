using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class MedicinePackagingConfiguration : IEntityTypeConfiguration<MedicinePackaging>
    {
        public void Configure(EntityTypeBuilder<MedicinePackaging> builder)
        {
            builder.Property(p => p.SellingPrice).HasPrecision(18, 2);

            builder.HasOne(p => p.Medicine)
                .WithMany(m => m.MedicinePackagings)
                .HasForeignKey(p => p.MedicineId)
                .HasConstraintName("FK_MedicinePackagings_Medicines_MedicineId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.MedicineUnit)
                .WithMany(u => u.MedicinePackagings)
                .HasForeignKey(p => p.MedicineUnitId)
                .HasConstraintName("FK_MedicinePackagings_MedicineUnits_MedicineUnitId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => new { p.MedicineId, p.MedicineUnitId }).IsUnique();
        }
    }
}
