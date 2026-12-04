using PharmacyMS.Domain.Branches.Enums;
using PharmacyMS.Domain.Branches.Entities;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Inventories;
using PharmacyMS.Domain.Inventories.Entities;

namespace PharmacyMS.Domain.Branches
{
    public class Branch : BaseEntity, ICreationEntity, IModificationEntity, ISoftDeletionEntity, IConcurrencyEntity
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string LicenseNumber { get; set; } = null!;
        public BranchStatus Status { get; set; } = BranchStatus.Active;
        public bool IsMainBranch { get; set; }

        public Address Address { get; set; } = null!;
        public ContactInfo ContactInfo { get; set; } = null!;

        // The User (Identity) class lives in Infrastructure, so only the id is kept here.
        public int? ManagerUserId { get; set; }

        public ICollection<BranchWorkingHour> WorkingHours { get; set; } = [];
        public ICollection<Inventory> Inventories { get; set; } = [];
        public ICollection<StockMovement> StockMovements { get; set; } = [];

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTimeOffset? SoftDeletedOn { get; set; }
        public string? SoftDeletedBy { get; set; }
        public byte[]? RowVersion { get; set; }
    }
}
