using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Domain.Inventories
{
    public class Inventory : BaseEntity, ICreationEntity, IModificationEntity, IConcurrencyEntity
    {
        public int QuantityOnHand { get; set; }

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public byte[]? RowVersion { get; set; }
    }
}