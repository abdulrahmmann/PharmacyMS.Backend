using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class MedicineBarcodeConfiguration : IEntityTypeConfiguration<MedicineBarcode>
    {
        public void Configure(EntityTypeBuilder<MedicineBarcode> builder)
        {
            builder.Property(b => b.Barcode).HasMaxLength(50).IsRequired();

            builder.HasOne(b => b.MedicinePackaging)
                .WithMany(p => p.MedicineBarcodes)
                .HasForeignKey(b => b.MedicinePackagingId)
                .HasConstraintName("FK_MedicineBarcodes_MedicinePackagings_MedicinePackagingId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(b => b.Barcode).IsUnique();
        }
    }
}
