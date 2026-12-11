namespace PharmacyMS.Application.Features.UserTypes.Commands.CreateUserType
{
    public sealed record CreateUserTypeRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
