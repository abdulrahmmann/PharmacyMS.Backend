using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Inventories.Entities;
using PharmacyMS.Domain.Medicines.Entities;

namespace PharmacyMS.Domain.Suppliers
{
    public class Supplier : BaseEntity, ICreationEntity, IModificationEntity, ISoftDeletionEntity, IActivationEntity
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? ContactPerson { get; set; }
        public string? TaxNumber { get; set; }
        public Address Address { get; set; } = null!;
        public ContactInfo ContactInfo { get; set; } = null!;

        public ICollection<MedicineBatch> MedicineBatches { get; set; } = [];
        public ICollection<StockMovement> StockMovements { get; set; } = [];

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
