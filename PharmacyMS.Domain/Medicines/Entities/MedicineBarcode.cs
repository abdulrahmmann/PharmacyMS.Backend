using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Domain.Medicines.Entities
{
    public class MedicineBarcode : BaseEntity, ICreationEntity
    {
        public string Barcode { get; set; } = null!;

        public int MedicinePackagingId { get; set; }
        public MedicinePackaging MedicinePackaging { get; set; } = null!;

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
    }
}
