namespace PharmacyMS.Application.Features.MedicineTypes.Queries.GetDeletedMedicineTypes
{
    public sealed record GetDeletedMedicineTypesResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
