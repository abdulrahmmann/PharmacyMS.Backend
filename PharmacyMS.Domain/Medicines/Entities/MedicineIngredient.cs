using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Domain.Medicines.Entities
{
    public class MedicineIngredient : BaseEntity, ICreationEntity, IModificationEntity
    {
        public decimal Strength { get; set; }
        public string StrengthUnit { get; set; } = null!;

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public int IngredientId { get; set; }
        public Ingredient Ingredient { get; set; } = null!;

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
    }
}