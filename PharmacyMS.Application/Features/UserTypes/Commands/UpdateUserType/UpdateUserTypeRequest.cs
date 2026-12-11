namespace PharmacyMS.Application.Features.UserTypes.Commands.UpdateUserType
{
    public sealed record UpdateUserTypeRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
