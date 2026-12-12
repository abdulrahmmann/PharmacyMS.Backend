using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineCategoryErrors
    {
        public static Error NameRequired => Error.Validation("MedicineCategory.Name.Required", "Category name is required.");
        public static Error NotFound => Error.NotFound("MedicineCategory.NotFound", "Category was not found.");
        public static Error NoMedicineCategoriesFound => Error.NoContent("MedicineCategory.NoMedicineCategoriesFound", "No medicine categories found.");
        public static Error NameDuplicate => Error.Conflict("MedicineCategory.Name.Duplicate", "A category with this name already exists.");
        public static Error InUse => Error.Conflict("MedicineCategory.InUse", "Cannot delete a category that has medicines.");
    }
}
