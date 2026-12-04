using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineUnitErrors
    {
        public static Error NameRequired => Error.Validation("MedicineUnit.Name.Required", "Unit name is required.");
        public static Error NotFound => Error.NotFound("MedicineUnit.NotFound", "Unit was not found.");
        public static Error NameDuplicate => Error.Conflict("MedicineUnit.Name.Duplicate", "A unit with this name already exists.");
        public static Error InUse => Error.Conflict("MedicineUnit.InUse", "Cannot delete a unit that has medicines.");
    }
}
