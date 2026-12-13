using PharmacyMS.Application.Common.DTOs;
using PharmacyMS.Application.Features.Medicines.Queries.Common;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicineById
{
    public sealed record GetMedicineByIdResponse
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string ScientificName { get; init; } = null!;
        public string Description { get; init; } = null!;
        public string Sku { get; init; } = null!;
        public string ImageUrl { get; init; } = null!;
        public bool RequiresPrescription { get; init; }

        public int MedicineCategoryId { get; init; }
        public string MedicineCategoryName { get; init; } = null!;
        public int MedicineTypeId { get; init; }
        public string MedicineTypeName { get; init; } = null!;
        public int MedicineBrandId { get; init; }
        public string MedicineBrandName { get; init; } = null!;
        public int DosageFormId { get; init; }
        public string DosageFormName { get; init; } = null!;
        public int ManufacturerId { get; init; }
        public string ManufacturerName { get; init; } = null!;
        public int BaseUnitId { get; init; }
        public string BaseUnitName { get; init; } = null!;

        public AuditDto Audit { get; init; } = null!;

        public IReadOnlyList<MedicinePackagingDto> Packagings { get; init; } = [];
        public IReadOnlyList<MedicineIngredientDto> Ingredients { get; init; } = [];
    }
}