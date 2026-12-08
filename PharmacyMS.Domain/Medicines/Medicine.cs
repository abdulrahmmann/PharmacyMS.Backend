using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Enums;

namespace PharmacyMS.Domain.Medicines
{
    public class Medicine : BaseEntity, ICreationEntity, IModificationEntity, ISoftDeletionEntity, IActivationEntity
    {
        public string Name { get; set; } = null!;
        public string ScientificName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Sku { get; set; } = null!;
        public bool RequiresPrescription { get; set; }
        public string ImageUrl { get; set; } = null!;

        public int MedicineCategoryId { get; set; }
        public MedicineCategory MedicineCategory { get; set; } = null!;

        public int MedicineTypeId { get; set; }
        public MedicineType MedicineType { get; set; } = null!;

        public int MedicineBrandId { get; set; }
        public MedicineBrand MedicineBrand { get; set; } = null!;

        public int BaseUnitId { get; set; }
        public MedicineUnit BaseUnit { get; set; } = null!;

        public int DosageFormId { get; set; }
        public DosageForm DosageForm { get; set; } = null!;

        public int ManufacturerId { get; set; }
        public Manufacturer Manufacturer { get; set; } = null!;

        public ICollection<MedicineBatch> MedicineBatches { get; set; } = [];
        public ICollection<MedicineIngredient> MedicineIngredients { get; set; } = [];
        public ICollection<MedicinePackaging> MedicinePackagings { get; set; } = [];

        public static ExpiryStatusEnum GetExpiryStatus(DateOnly expiryDate, DateOnly today, int warningDays = 90)
            => expiryDate <= today ? ExpiryStatusEnum.Expired :
               expiryDate <= today.AddDays(warningDays) ? ExpiryStatusEnum.ExpiringSoon : ExpiryStatusEnum.Valid;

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