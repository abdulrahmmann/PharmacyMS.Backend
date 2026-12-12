namespace PharmacyMS.Application.Features.MedicineCategories.Commands.CreateMedicineCategory
{
    public sealed record CreateMedicineCategoryRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
