using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Ingredients.Queries.GetDeletedIngredients
{
    public sealed record GetDeletedIngredientsQuery : IQuery<IReadOnlyList<GetDeletedIngredientsResponse>>;
}
