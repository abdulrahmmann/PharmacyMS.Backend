namespace PharmacyMS.Application.Features.MedicineCategories.Commands.UpdateMedicineCategory
{
    public sealed record UpdateMedicineCategoryRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
