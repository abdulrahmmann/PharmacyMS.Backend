using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicinePackagingErrors
    {
        public static Error QuantityInvalid => Error.Validation("MedicinePackaging.Quantity.Invalid", "Quantity in base unit must be greater than zero.");
        public static Error PriceInvalid => Error.Validation("MedicinePackaging.Price.Invalid", "Selling price must be greater than zero.");
        public static Error BaseUnitQuantityInvalid => Error.Validation("MedicinePackaging.BaseUnit.QuantityInvalid", "The base unit packaging must have a quantity of 1.");
        public static Error NotFound => Error.NotFound("MedicinePackaging.NotFound", "Packaging was not found.");
        public static Error UnitDuplicate => Error.Conflict("MedicinePackaging.Unit.Duplicate", "This medicine already has a packaging with this unit.");
        public static Error DefaultSaleUnitRequired => Error.BusinessRule("MedicinePackaging.DefaultSaleUnit.Required", "A medicine must have exactly one default sale unit.");
        public static Error DefaultPurchaseUnitRequired => Error.BusinessRule("MedicinePackaging.DefaultPurchaseUnit.Required", "A medicine must have exactly one default purchase unit.");
        public static Error InUse => Error.Conflict("MedicinePackaging.InUse", "Cannot delete a packaging that was used in sales or purchases.");
    }
}
