using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Sales.Entities;
using PharmacyMS.Domain.Sales.Enums;
using PharmacyMS.Domain.Users;

namespace PharmacyMS.Domain.Sales
{
    public class Sale : BaseEntity, ICreationEntity, IModificationEntity
    {
        public string Number { get; set; } = null!;
        public DateTimeOffset SoldAt { get; set; }
        public decimal TotalAmount { get; set; }
        public SaleStatusEnum Status { get; set; } = SaleStatusEnum.Completed;
        public string? Notes { get; set; }

        public int BranchId { get; set; }
        public Branch Branch { get; set; } = null!;

        public int SoldByUserId { get; set; }
        public User SoldByUser { get; set; } = null!;

        public DateTimeOffset? VoidedAt { get; set; }
        public int? VoidedByUserId { get; set; }
        public User? VoidedByUser { get; set; }
        public string? VoidReason { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = [];

        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
