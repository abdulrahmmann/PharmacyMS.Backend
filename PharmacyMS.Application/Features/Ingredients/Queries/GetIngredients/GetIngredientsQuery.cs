using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Ingredients.Queries.GetIngredients
{
    public sealed record GetIngredientsQuery : IQuery<IReadOnlyList<GetIngredientsResponse>>;
}
