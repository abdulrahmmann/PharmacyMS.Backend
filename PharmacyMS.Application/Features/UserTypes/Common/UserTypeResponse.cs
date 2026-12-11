namespace PharmacyMS.Application.Features.UserTypes.Common
{
    public sealed record UserTypeResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        int UsersCount
    );
}
