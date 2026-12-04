using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Domain.Medicines.Entities
{
    public class Ingredient : BaseEntity, ICreationEntity, IModificationEntity, ISoftDeletionEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<MedicineIngredient> MedicineIngredients { get; set; } = [];

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTimeOffset? SoftDeletedOn { get; set; }
        public string? SoftDeletedBy { get; set; }
    }
}
