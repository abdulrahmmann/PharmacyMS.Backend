namespace PharmacyMS.Application.Features.MedicineBrands.Queries.GetDeletedMedicineBrands
{
    public sealed record GetDeletedMedicineBrandsResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
