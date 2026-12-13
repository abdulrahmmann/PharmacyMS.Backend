using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Domain.Medicines.Errors
{
    public static class IngredientErrors
    {
        public static Error NameRequired => Error.Validation("Ingredient.Name.Required", "Ingredient name is required.");
        public static Error NotFound => Error.NotFound("Ingredient.NotFound", "Ingredient was not found.");
        public static Error NoIngredientsFound => Error.NoContent("Ingredient.NoIngredientsFound", "No ingredients found.");
        public static Error NameDuplicate => Error.Conflict("Ingredient.Name.Duplicate", "An ingredient with this name already exists.");
        public static Error InUse => Error.Conflict("Ingredient.InUse", "Cannot delete an ingredient used by medicines.");
    }
}
