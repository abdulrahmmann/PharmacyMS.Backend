using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Domain.Medicines.Entities
{
    public class MedicineCategory : BaseEntity, ICreationEntity, IModificationEntity, ISoftDeletionEntity, IActivationEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public ICollection<Medicine> Medicines { get; set; } = [];

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTimeOffset? SoftDeletedOn { get; set; }
        public string? SoftDeletedBy { get; set; }
        public DateTimeOffset? ActivationOn { get; set; }
        public string? ActivationBy { get; set; }
    }
}