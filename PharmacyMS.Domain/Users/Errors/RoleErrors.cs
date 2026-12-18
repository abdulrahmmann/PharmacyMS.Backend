using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Users.Errors
{
    public static class RoleErrors
    {
        public static Error NotFound => Error.NotFound("Role.NotFound", "Role was not found.");
        public static Error NoRolesFound => Error.NoContent("Role.NoRolesFound", "No roles found.");
    }
}
