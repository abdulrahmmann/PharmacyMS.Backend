using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Inventories.Enums;

namespace PharmacyMS.Domain.Inventories.Entities
{
    public class StockMovement : BaseEntity, ICreationEntity
    {
        public StockMovementTypeEnum StockMovementTypeEnumType { get; set; }
        public int QuantityChange { get; set; }
        public int BalanceAfter { get; set; }
        public decimal UnitCost { get; set; }
        public string ReferenceNumber { get; set; } = null!;
        public string? Notes { get; set; }

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
    }
}
