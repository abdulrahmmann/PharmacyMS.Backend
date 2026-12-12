namespace PharmacyMS.Application.Features.Manufacturers.Queries.GetDeletedManufacturers
{
    public sealed record GetDeletedManufacturersResponse(
        int Id,
        string Name,
        string? Description,
        string? Country,
        string Phone,
        string Email,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
