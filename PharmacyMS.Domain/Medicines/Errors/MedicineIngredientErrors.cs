using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class MedicineIngredientErrors
    {
        public static Error StrengthInvalid => Error.Validation("MedicineIngredient.Strength.Invalid", "Ingredient strength must be greater than zero.");
        public static Error StrengthUnitRequired => Error.Validation("MedicineIngredient.StrengthUnit.Required", "Ingredient strength unit is required.");
        public static Error NotFound => Error.NotFound("MedicineIngredient.NotFound", "Medicine ingredient was not found.");
        public static Error AlreadyAdded => Error.Conflict("MedicineIngredient.AlreadyAdded", "This ingredient is already added to the medicine.");
    }
}
