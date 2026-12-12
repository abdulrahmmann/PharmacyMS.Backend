namespace PharmacyMS.Application.Features.MedicineCategories.Queries.GetDeletedMedicineCategories
{
    public sealed record GetDeletedMedicineCategoriesResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
