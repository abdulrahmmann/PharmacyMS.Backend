using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Users.Errors
{
    public static class UserErrors
    {
        public static Error NotFound => Error.NotFound("User.NotFound", "User was not found.");
        public static Error NoUsersFound => Error.NoContent("User.NoUsersFound", "No users found.");
        public static Error UserNameAlreadyExists => Error.Conflict("User.UserName.AlreadyExists", "Username is already taken.");
        public static Error EmailAlreadyExists => Error.Conflict("User.Email.AlreadyExists", "Email is already in use.");
        public static Error NationalIdAlreadyExists => Error.Conflict("User.NationalId.AlreadyExists", "National ID is already registered.");
        public static Error UserTypeNotFound => Error.NotFound("User.UserType.NotFound", "User type was not found.");
        public static Error BranchNotFound => Error.NotFound("User.Branch.NotFound", "Branch was not found.");
        public static Error AlreadyActive => Error.Conflict("User.AlreadyActive", "User is already active.");
        public static Error AlreadyInactive => Error.Conflict("User.AlreadyInactive", "User is already inactive.");
        public static Error CannotDeactivateSelf => Error.BusinessRule("User.CannotDeactivateSelf", "You cannot deactivate your own account.");
        public static Error AlreadyLocked => Error.Conflict("User.AlreadyLocked", "User is already locked.");
        public static Error NotLocked => Error.Conflict("User.NotLocked", "User is not locked.");
        public static Error CannotLockSelf => Error.BusinessRule("User.CannotLockSelf", "You cannot lock your own account.");
        public static Error AlreadyDeleted => Error.Conflict("User.AlreadyDeleted", "User is already deleted.");
        public static Error NotDeleted => Error.Conflict("User.NotDeleted", "User is not deleted.");
        public static Error CannotDeleteSelf => Error.BusinessRule("User.CannotDeleteSelf", "You cannot delete your own account.");
        public static Error Unauthenticated => Error.Unauthorized("User.Unauthenticated", "User is not authenticated.");
        public static Error InvalidCredentials => Error.Unauthorized("User.InvalidCredentials", "Invalid email or password.");
        public static Error Inactive => Error.Forbidden("User.Inactive", "Account is not active.");
        public static Error LockedOut => Error.Forbidden("User.LockedOut", "Account is locked out.");

        public static Error IsBranchManager => Error.BusinessRule("User.IsBranchManager", "User is a branch manager. Unassign them from the branch before deleting.");

        public static Error InvalidCurrentPassword => Error.Validation("User.InvalidCurrentPassword", "Current password is incorrect.");
    }
}
