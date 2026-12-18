namespace PharmacyMS.Application.Features.Roles.Queries.GetRoles
{
    public sealed record GetRolesResponse(int Id, string Name, int ConnectedUsers);
}