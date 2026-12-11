namespace PharmacyMS.Application.Features.UserTypes.Queries.GetDeletedUserTypes
{
    public sealed record GetDeletedUserTypesResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
