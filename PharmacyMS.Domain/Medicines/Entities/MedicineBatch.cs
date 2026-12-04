using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Inventories;
using PharmacyMS.Domain.Inventories.Entities;
using PharmacyMS.Domain.Medicines.Enums;
using PharmacyMS.Domain.Sales.Entities;
using PharmacyMS.Domain.Suppliers;

namespace PharmacyMS.Domain.Medicines.Entities
{
    public class MedicineBatch : BaseEntity, ICreationEntity, IModificationEntity
    {
        public string BatchNumber { get; set; } = null!;
        public DateOnly ManufactureDate { get; set; }
        public DateOnly ExpiryDate { get; set; }
        public decimal CostPerBaseUnit { get; set; }

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public ICollection<Inventory> Inventories { get; set; } = [];
        public ICollection<StockMovement> StockMovements { get; set; } = [];
        public ICollection<SaleItem> SaleItems { get; set; } = [];

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }

        public ExpiryStatusEnum GetExpiryStatus(DateOnly today, int warningDays = 90) =>
            ExpiryDate <= today ? ExpiryStatusEnum.Expired :
            ExpiryDate <= today.AddDays(warningDays) ? ExpiryStatusEnum.ExpiringSoon : ExpiryStatusEnum.Valid;
    }
}
