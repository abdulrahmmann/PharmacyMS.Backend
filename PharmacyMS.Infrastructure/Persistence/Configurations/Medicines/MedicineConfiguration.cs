using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
    {
        public void Configure(EntityTypeBuilder<Medicine> builder)
        {
            builder.HasQueryFilter(m => m.SoftDeletedOn == null);
            builder.Property(m => m.Name).HasMaxLength(200).IsRequired();
            builder.Property(m => m.ScientificName).HasMaxLength(200).IsRequired();
            builder.Property(m => m.Description).HasMaxLength(1000).IsRequired();
            builder.Property(m => m.Sku).HasMaxLength(50).IsRequired();
            builder.Property(m => m.ImageUrl).HasMaxLength(500).IsRequired();

            builder.HasOne(m => m.MedicineCategory)
                .WithMany(c => c.Medicines)
                .HasForeignKey(m => m.MedicineCategoryId)
                .HasConstraintName("FK_Medicines_MedicineCategories_MedicineCategoryId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.MedicineType)
                .WithMany(t => t.Medicines)
                .HasForeignKey(m => m.MedicineTypeId)
                .HasConstraintName("FK_Medicines_MedicineTypes_MedicineTypeId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.MedicineBrand)
                .WithMany(b => b.Medicines)
                .HasForeignKey(m => m.MedicineBrandId)
                .HasConstraintName("FK_Medicines_MedicineBrands_MedicineBrandId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.BaseUnit)
                .WithMany(u => u.Medicines)
                .HasForeignKey(m => m.BaseUnitId)
                .HasConstraintName("FK_Medicines_MedicineUnits_BaseUnitId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.DosageForm)
                .WithMany(d => d.Medicines)
                .HasForeignKey(m => m.DosageFormId)
                .HasConstraintName("FK_Medicines_DosageForms_DosageFormId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.Manufacturer)
                .WithMany(m => m.Medicines)
                .HasForeignKey(m => m.ManufacturerId)
                .HasConstraintName("FK_Medicines_Manufacturers_ManufacturerId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(m => m.Sku).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
            builder.HasIndex(m => m.Name);
            builder.HasIndex(m => m.ScientificName);
        }
    }
}
