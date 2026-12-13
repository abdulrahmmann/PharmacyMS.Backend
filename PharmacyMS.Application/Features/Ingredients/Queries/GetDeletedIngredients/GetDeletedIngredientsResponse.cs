namespace PharmacyMS.Application.Features.Ingredients.Queries.GetDeletedIngredients
{
    public sealed record GetDeletedIngredientsResponse(
        int Id,
        string Name,
        string? Description,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
