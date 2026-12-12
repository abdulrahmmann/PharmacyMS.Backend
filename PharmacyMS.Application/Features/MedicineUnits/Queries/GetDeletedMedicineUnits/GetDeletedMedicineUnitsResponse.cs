namespace PharmacyMS.Application.Features.MedicineUnits.Queries.GetDeletedMedicineUnits
{
    public sealed record GetDeletedMedicineUnitsResponse(
        int Id,
        string Name,
        string? Description,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
