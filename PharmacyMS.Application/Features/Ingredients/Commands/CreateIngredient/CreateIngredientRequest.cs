namespace PharmacyMS.Application.Features.Ingredients.Commands.CreateIngredient
{
    public sealed record CreateIngredientRequest(
        string Name,
        string? Description
    );
}
