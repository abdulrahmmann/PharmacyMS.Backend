namespace PharmacyMS.Application.Features.DosageForms.Queries.GetDeletedDosageForms
{
    public sealed record GetDeletedDosageFormsResponse(
        int Id,
        string Name,
        string? Description,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
