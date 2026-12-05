using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Infrastructure.Persistence.Configurations.Medicines
{
    public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
    {
        public void Configure(EntityTypeBuilder<Ingredient> builder)
        {
            builder.HasQueryFilter(e => e.SoftDeletedOn == null);
            builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
            builder.Property(e => e.Description).HasMaxLength(500);

            builder.HasIndex(e => e.Name).IsUnique().HasFilter("[SoftDeletedOn] IS NULL");
        }
    }
}
