using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Users.Errors
{
    public static class UserTypeErrors
    {
        public static Error NotFound => Error.NotFound("UserType.NotFound", "User type was not found.");
        public static Error NoUserTypesFound => Error.NoContent("UserType.NoUserTypesFound", "No user types found.");
        public static Error NameAlreadyExists => Error.Conflict("UserType.Name.AlreadyExists", "A user type with this name already exists.");
        public static Error InUse => Error.BusinessRule("UserType.InUse", "User type is assigned to users and cannot be deleted.");
    }
}
