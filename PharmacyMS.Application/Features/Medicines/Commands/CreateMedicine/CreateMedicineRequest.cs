using PharmacyMS.Application.Features.Medicines.Commands.Common;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public sealed record CreateMedicineRequest(
        string Name,
        string ScientificName,
        string? Description,
        string Sku,
        bool RequiresPrescription,
        string? ImageUrl,
        int MedicineCategoryId,
        int MedicineTypeId,
        int MedicineBrandId,
        int BaseUnitId,
        int DosageFormId,
        int ManufacturerId,
        IReadOnlyCollection<MedicineIngredientRequest> MedicineIngredients,
        IReadOnlyCollection<MedicinePackagingRequest> MedicinePackagings
    ) : IMedicineRequest;
}