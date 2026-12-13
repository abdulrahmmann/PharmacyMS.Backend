using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Ingredients.Commands.RestoreIngredient
{
    public sealed class RestoreIngredientCommandHandler(
        ICoreRepository<Ingredient> ingredientRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreIngredientCommandHandler> logger
        ) : ICommandHandler<RestoreIngredientCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreIngredientCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreIngredientCommandHandler is called with IngredientId: {IngredientId}", command.IngredientId);

            var result = new ServiceOperationResult();

            if (command.IngredientId <= 0)
            {
                logger.LogWarning("RestoreIngredient validation failed: invalid IngredientId {IngredientId}", command.IngredientId);
                result.AddError(Error.Validation("Ingredient.Id", "Ingredient id must be greater than 0."));
                return result;
            }

            var ingredient = await ingredientRepository.GetSingleAsync(
                options: new QueryOptions<Ingredient>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = i => i.Id == command.IngredientId && i.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (ingredient is null)
            {
                logger.LogWarning("RestoreIngredient failed: deleted ingredient {IngredientId} not found", command.IngredientId);
                result.AddError(IngredientErrors.NotFound);
                return result;
            }

            var nameExists = await ingredientRepository.AnyAsync(
                predicate: i => i.Name == ingredient.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreIngredient failed: name {Name} is now used by another ingredient", ingredient.Name);
                result.AddError(IngredientErrors.NameDuplicate);
                return result;
            }

            ingredient.SoftDeletedOn = null;
            ingredient.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Ingredient {IngredientId} ({Name}) restored", ingredient.Id, ingredient.Name);

            return result;
        }
    }
}
