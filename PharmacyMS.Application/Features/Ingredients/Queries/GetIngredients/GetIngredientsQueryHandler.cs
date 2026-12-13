using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Ingredients.Queries.GetIngredients
{
    public sealed class GetIngredientsQueryHandler(
        ICoreRepository<Ingredient> ingredientRepository,
        ILogger<GetIngredientsQueryHandler> logger
        ) : IQueryHandler<GetIngredientsQuery, IReadOnlyList<GetIngredientsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetIngredientsResponse>>> Handle(GetIngredientsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetIngredientsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetIngredientsResponse>>();

            var ingredients = await ingredientRepository.GetListAsync(
                selector: IngredientSelector,
                options: new QueryOptions<Ingredient>
                {
                    OrderBy = q => q.OrderBy(i => i.Name)
                },
                cancellationToken: cancellationToken);

            if (ingredients.Count == 0)
            {
                logger.LogInformation("GetIngredients returned no ingredients");
                result.AddError(IngredientErrors.NoIngredientsFound);
                return result;
            }

            logger.LogInformation("GetIngredients returned {Count} ingredients", ingredients.Count);

            result.Result = ingredients;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Ingredient, GetIngredientsResponse>> IngredientSelector =
            ingredient => new GetIngredientsResponse(
                ingredient.Id,
                ingredient.Name,
                ingredient.Description,
                ingredient.MedicineIngredients.Count());
        #endregion
    }
}
