using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Sales.Entities;

namespace PharmacyMS.Domain.Medicines.Entities
{
    public class MedicinePackaging : BaseEntity, ICreationEntity, IModificationEntity, IActivationEntity
    {
        public int QuantityInBaseUnit { get; set; }
        public decimal SellingPrice { get; set; }
        public bool IsDefaultSaleUnit { get; set; }
        public bool IsDefaultPurchaseUnit { get; set; }

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public int MedicineUnitId { get; set; }
        public MedicineUnit MedicineUnit { get; set; } = null!;

        public ICollection<MedicineBarcode> MedicineBarcodes { get; set; } = [];
        public ICollection<SaleItem> SaleItems { get; set; } = [];

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTimeOffset? ActivationOn { get; set; }
        public string? ActivationBy { get; set; }
    }
}
