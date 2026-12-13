using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Ingredients.Queries.GetDeletedIngredients
{
    public sealed class GetDeletedIngredientsQueryHandler(
        ICoreRepository<Ingredient> ingredientRepository,
        ILogger<GetDeletedIngredientsQueryHandler> logger
        ) : IQueryHandler<GetDeletedIngredientsQuery, IReadOnlyList<GetDeletedIngredientsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedIngredientsResponse>>> Handle(GetDeletedIngredientsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedIngredientsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedIngredientsResponse>>();

            var ingredients = await ingredientRepository.GetListAsync(
                selector: DeletedIngredientSelector,
                options: new QueryOptions<Ingredient>
                {
                    IncludeSoftDeletion = true,
                    Predicate = i => i.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(i => i.SoftDeletedOn).ThenBy(i => i.Id)
                },
                cancellationToken: cancellationToken);

            if (ingredients.Count == 0)
            {
                logger.LogInformation("GetDeletedIngredients returned no ingredients");
                result.AddError(IngredientErrors.NoIngredientsFound);
                return result;
            }

            logger.LogInformation("GetDeletedIngredients returned {Count} ingredients", ingredients.Count);

            result.Result = ingredients;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Ingredient, GetDeletedIngredientsResponse>> DeletedIngredientSelector =
            ingredient => new GetDeletedIngredientsResponse(
                ingredient.Id,
                ingredient.Name,
                ingredient.Description,
                ingredient.SoftDeletedOn,
                ingredient.SoftDeletedBy);
        #endregion
    }
}
