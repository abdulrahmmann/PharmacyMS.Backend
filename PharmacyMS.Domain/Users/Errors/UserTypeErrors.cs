using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Users.Errors
{
    public static class UserTypeErrors
    {
        public static Error NotFound => Error.NotFound("UserType.NotFound", "User type was not found.");
        public static Error NoUserTypesFound => Error.NoContent("UserType.NoUserTypesFound", "No user types found.");
    }
}
