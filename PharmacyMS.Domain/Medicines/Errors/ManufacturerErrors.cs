using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class ManufacturerErrors
    {
        public static Error NameRequired => Error.Validation("Manufacturer.Name.Required", "Manufacturer name is required.");
        public static Error ContactInfoRequired => Error.Validation("Manufacturer.ContactInfo.Required", "Manufacturer contact info is required.");
        public static Error NotFound => Error.NotFound("Manufacturer.NotFound", "Manufacturer was not found.");
        public static Error NoManufacturersFound => Error.NoContent("Manufacturer.NoManufacturersFound", "No manufacturers found.");
        public static Error NameDuplicate => Error.Conflict("Manufacturer.Name.Duplicate", "A manufacturer with this name already exists.");
        public static Error InUse => Error.Conflict("Manufacturer.InUse", "Cannot delete a manufacturer that has medicines.");
    }
}
