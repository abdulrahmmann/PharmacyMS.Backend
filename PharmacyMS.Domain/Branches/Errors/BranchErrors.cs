using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Branches.Errors
{
    public static class BranchErrors
    {
        public static Error NotFound => Error.NotFound(
            code: "Branch.NotFound",
            message: "Branch was not found.");

        public static Error NoBranchesFound => Error.NoContent(
            code: "Branch.NoBranchesFound",
            message: "No branches found.");

        public static Error CodeDuplicate => Error.Conflict(
            code: "Branch.Code.Duplicate",
            message: "A branch with this code already exists.");

        public static Error NameDuplicate => Error.Conflict(
            code: "Branch.Name.Duplicate",
            message: "A branch with this name already exists.");

        public static Error LicenseNumberDuplicate => Error.Conflict(
            code: "Branch.LicenseNumber.Duplicate",
            message: "A branch with this license number already exists.");

        public static Error ConcurrencyConflict => Error.Conflict(
            code: "Branch.ConcurrencyConflict",
            message: "The branch was modified by another user. Reload and try again.");

        public static Error HasUsers => Error.BusinessRule(
            code: "Branch.HasUsers",
            message: "Branch has assigned users and cannot be deleted.");

        public static Error MainBranchAlreadyExists => Error.BusinessRule(
            code: "Branch.MainBranch.AlreadyExists",
            message: "Another branch is already the main branch.");

        public static Error CannotDeleteMainBranch => Error.BusinessRule(
            code: "Branch.MainBranch.CannotDelete",
            message: "The main branch cannot be deleted.");

        public static Error ManagerNotFound => Error.NotFound(
            code: "Branch.ManagerId.NotFound",
            message: "The selected manager was not found.");

        public static Error ManagerNotInBranch => Error.BusinessRule(
            code: "Branch.Manager.NotInBranch",
            message: "The selected manager must belong to this branch.");

        public static Error ManagerInactive => Error.BusinessRule(
            code: "Branch.Manager.Inactive",
            message: "The selected manager is not active.");

        public static Error ManagerAlreadyAssigned => Error.Conflict(
            code: "Branch.Manager.AlreadyAssigned",
            message: "This user is already the manager of this branch.");

        public static Error HasManager => Error.Conflict(
            code: "Branch.Manager.AlreadyHasManager",
            message: "Branch already has a manager. Unassign the current manager first.");

        public static Error NoManager => Error.BusinessRule(
            code: "Branch.Manager.None",
            message: "Branch has no manager assigned.");

        public static Error StatusUnchanged => Error.Conflict(
            code: "Branch.Status.Unchanged",
            message: "Branch already has this status.");

        public static Error ManagerOfAnotherBranch => Error.Conflict(
            code: "Branch.Manager.OfAnotherBranch",
            message: "This user is already the manager of another branch.");

        // Fields
        public static Error NameRequired => Error.Validation(
            code: "Branch.Name.Required",
            message: "Branch name is required.");

        public static Error CodeRequired => Error.Validation(
            code: "Branch.Code.Required",
            message: "Branch code is required.");

        public static Error LicenseNumberRequired => Error.Validation(
            code: "Branch.LicenseNumber.Required",
            message: "Branch license number is required.");

        // Contact
        public static Error PhoneRequired => Error.Validation(
            code: "Branch.Contact.Phone.Required",
            message: "Branch phone number is required.");

        public static Error PhoneInvalid => Error.Validation(
            code: "Branch.Contact.Phone.Invalid",
            message: "Branch phone number is not valid.");

        public static Error PhoneTooLong => Error.Validation(
            code: "Branch.Contact.Phone.TooLong",
            message: "Branch phone number must not exceed 10 characters.");

        public static Error EmailInvalid => Error.Validation(
            code: "Branch.Contact.Email.Invalid",
            message: "Branch email address is not valid.");

        // Address
        public static Error StreetRequired => Error.Validation(
            code: "Branch.Address.Street.Required",
            message: "Branch street is required.");

        public static Error CityRequired => Error.Validation(
            code: "Branch.Address.City.Required",
            message: "Branch city is required.");

        public static Error CountryRequired => Error.Validation(
            code: "Branch.Address.Country.Required",
            message: "Branch country is required.");

        public static Error LatitudeInvalid => Error.Validation(
            code: "Branch.Address.Latitude.Invalid",
            message: "Latitude must be between -90 and 90.");

        public static Error LongitudeInvalid => Error.Validation(
            code: "Branch.Address.Longitude.Invalid",
            message: "Longitude must be between -180 and 180.");

        public static Error CoordinatesIncomplete => Error.Validation(
            code: "Branch.Address.Coordinates.Incomplete",
            message: "Latitude and longitude must be provided together.");

        // Working hours
        public static Error WorkingHoursRequired => Error.Validation(
            code: "Branch.WorkingHours.Required",
            message: "Branch working hours are required.");

        public static Error WorkingDayDuplicated => Error.Validation(
            code: "Branch.WorkingHours.DayDuplicated",
            message: "Each day can appear only once.");

        public static Error ClosedAnd24Hours => Error.Validation(
            code: "Branch.WorkingHours.ClosedAnd24Hours",
            message: "A day can't be both closed and open 24 hours.");

        public static Error OpeningTimeRequired => Error.Validation(
            code: "Branch.WorkingHours.OpeningTime.Required",
            message: "Opening time is required when the branch is open and not open 24 hours.");

        public static Error ClosingTimeRequired => Error.Validation(
            code: "Branch.WorkingHours.ClosingTime.Required",
            message: "Closing time is required when the branch is open and not open 24 hours.");

        public static Error OpeningEqualsClosing => Error.Validation(
            code: "Branch.WorkingHours.SameOpeningAndClosing",
            message: "Opening and closing time can't be the same.");

        public static Error TimesNotAllowedWhen24Hours => Error.Validation(
            code: "Branch.WorkingHours.TimesNotAllowedWhen24Hours",
            message: "Opening/closing times must not be set when the branch is open 24 hours.");

        public static Error TimesNotAllowedWhenClosed => Error.Validation(
            code: "Branch.WorkingHours.TimesNotAllowedWhenClosed",
            message: "Opening/closing times must not be set on a closed day.");
    }
}