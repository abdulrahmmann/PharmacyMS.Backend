using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineTypeErrors
    {
        public static Error NameRequired => Error.Validation("MedicineType.Name.Required", "Type name is required.");
        public static Error NotFound => Error.NotFound("MedicineType.NotFound", "Type was not found.");
        public static Error NoMedicineTypesFound => Error.NoContent("MedicineType.NoMedicineTypesFound", "No medicine types found.");
        public static Error NameDuplicate => Error.Conflict("MedicineType.Name.Duplicate", "A type with this name already exists.");
        public static Error InUse => Error.Conflict("MedicineType.InUse", "Cannot delete a type that has medicines.");
    }
}
