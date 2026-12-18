namespace PharmacyMS.Application.Features.Medicines.Commands.Common
{
    public interface IMedicineRequest
    {
        string Name { get; }
        string ScientificName { get; }
        string? Description { get; }
        string Sku { get; }
        bool RequiresPrescription { get; }
        string? ImageUrl { get; }
        int MedicineCategoryId { get; }
        int MedicineTypeId { get; }
        int MedicineBrandId { get; }
        int BaseUnitId { get; }
        int DosageFormId { get; }
        int ManufacturerId { get; }
        IReadOnlyCollection<MedicineIngredientRequest> MedicineIngredients { get; }
        IReadOnlyCollection<MedicinePackagingRequest> MedicinePackagings { get; }
    }
}
