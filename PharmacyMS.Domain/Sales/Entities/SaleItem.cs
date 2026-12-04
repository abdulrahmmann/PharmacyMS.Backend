using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Domain.Sales.Entities
{
    public class SaleItem : BaseEntity
    {
        public int Quantity { get; set; }
        public int QuantityInBaseUnit { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal UnitCost { get; set; }
        public decimal LineTotal { get; set; }

        public int SaleId { get; set; }
        public Sale Sale { get; set; } = null!;

        public int MedicinePackagingId { get; set; }
        public MedicinePackaging MedicinePackaging { get; set; } = null!;

        public int MedicineBatchId { get; set; }
        public MedicineBatch MedicineBatch { get; set; } = null!;
    }
}