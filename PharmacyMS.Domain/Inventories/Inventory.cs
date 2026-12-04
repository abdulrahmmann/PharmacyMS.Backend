using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Domain.Inventories
{
    // One row per (Branch, MedicineBatch): how much of that batch the branch holds.
    public class Inventory : BaseEntity, ICreationEntity, IModificationEntity, IConcurrencyEntity
    {
        public int QuantityOnHand { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public int MedicineBatchId { get; set; }
        public MedicineBatch MedicineBatch { get; set; } = null!;

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public byte[]? RowVersion { get; set; }
    }
}