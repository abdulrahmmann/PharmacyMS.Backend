using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Inventories.Enums;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Suppliers;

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

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public int MedicineBatchId { get; set; }
        public MedicineBatch MedicineBatch { get; set; } = null!;

        // Only for Purchase movements (see StockMovementErrors.SupplierRequired / SupplierNotAllowed).
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
    }
}
