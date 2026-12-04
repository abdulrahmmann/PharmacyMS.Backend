using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class MedicineIngredientConfiguration : IEntityTypeConfiguration<MedicineIngredient>
    {
        public void Configure(EntityTypeBuilder<MedicineIngredient> builder)
        {
            builder.Property(mi => mi.Strength).HasPrecision(18, 4);
            builder.Property(mi => mi.StrengthUnit).HasMaxLength(20).IsRequired();

            builder.HasOne(mi => mi.Medicine)
                .WithMany(m => m.MedicineIngredients)
                .HasForeignKey(mi => mi.MedicineId)
                .HasConstraintName("FK_MedicineIngredients_Medicines_MedicineId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(mi => mi.Ingredient)
                .WithMany(i => i.MedicineIngredients)
                .HasForeignKey(mi => mi.IngredientId)
                .HasConstraintName("FK_MedicineIngredients_Ingredients_IngredientId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(mi => new { mi.MedicineId, mi.IngredientId }).IsUnique();
        }
    }
}
