namespace PharmacyMS.Application.Features.Ingredients.Commands.UpdateIngredient
{
    public sealed record UpdateIngredientRequest(
        string Name,
        string? Description
    );
}
