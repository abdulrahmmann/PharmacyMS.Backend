using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineErrors
    {
        public static Error NameRequired => Error.Validation("Medicine.Name.Required", "Medicine name is required.");
        public static Error ScientificNameRequired => Error.Validation("Medicine.ScientificName.Required", "Scientific name is required.");
        public static Error DescriptionRequired => Error.Validation("Medicine.Description.Required", "Description is required.");
        public static Error ImageUrlRequired => Error.Validation("Medicine.ImageUrl.Required", "Image URL is required.");
        public static Error MedicineBrandRequired => Error.Validation("Medicine.MedicineBrand.Required", "Brand is required.");
        public static Error SkuRequired => Error.Validation("Medicine.Sku.Required", "SKU is required.");
        public static Error SkuAlreadyExists => Error.Validation("Medicine.Sku.AlreadyExists", "A medicine with this SKU already exists.");
        public static Error BaseUnitNotFound => Error.NotFound("Medicine.BaseUnit.NotFound", "The selected base unit was not found.");
        public static Error PackagingRequired => Error.BusinessRule("Medicine.Packaging.Required", "A medicine must have at least one packaging.");

        public static Error LookupNotFound(string lookup) => Error.NotFound($"Medicine.{lookup} NotFound", $"{lookup} was not found.");
        public static Error NoMedicinesFound => Error.NoContent("Medicine.NoMedicinesFound", "No medicines found.");
        public static Error NotFound => Error.NotFound("Medicine.NotFound", "Medicine was not found.");
        public static Error NameDuplicate => Error.Conflict("Medicine.Name.Duplicate", "A medicine with this Name already exists.");
        public static Error SkuDuplicate => Error.Conflict("Medicine.Sku.Duplicate", "A medicine with this SKU already exists.");
        public static Error HasBatches => Error.Conflict("Medicine.HasBatches", "Cannot delete a medicine that has batches.");
        public static Error BaseUnitChangeNotAllowed => Error.Conflict("Medicine.BaseUnit.ChangeNotAllowed", "Cannot change the base unit of a medicine that has batches.");
        public static Error PackagingIdNotAllowed => Error.Validation("Medicine.Packaging.IdNotAllowed", "Packaging id must be empty when creating a medicine.");
    }
}
