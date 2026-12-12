using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineBrandErrors
    {
        public static Error NameRequired => Error.Validation("MedicineBrand.Name.Required", "Brand name is required.");
        public static Error NotFound => Error.NotFound("MedicineBrand.NotFound", "Brand was not found.");
        public static Error NoMedicineBrandsFound => Error.NoContent("MedicineBrand.NoMedicineBrandsFound", "No medicine brands found.");
        public static Error NameDuplicate => Error.Conflict("MedicineBrand.Name.Duplicate", "A brand with this name already exists.");
        public static Error InUse => Error.Conflict("MedicineBrand.InUse", "Cannot delete a brand that has medicines.");
    }
}
