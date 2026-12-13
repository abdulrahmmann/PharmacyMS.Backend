using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Ingredients.Commands.DeleteIngredient
{
    public sealed class DeleteIngredientCommandHandler(
        ICoreRepository<Ingredient> ingredientRepository,
        ICoreRepository<MedicineIngredient> medicineIngredientRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteIngredientCommandHandler> logger
        ) : ICommandHandler<DeleteIngredientCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteIngredientCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteIngredientCommandHandler is called with IngredientId: {IngredientId}", command.IngredientId);

            var result = new ServiceOperationResult();

            if (command.IngredientId <= 0)
            {
                logger.LogWarning("DeleteIngredient validation failed: invalid IngredientId {IngredientId}", command.IngredientId);
                result.AddError(Error.Validation("Ingredient.Id", "Ingredient id must be greater than 0."));
                return result;
            }

            var ingredient = await ingredientRepository.GetSingleAsync(
                options: new QueryOptions<Ingredient>
                {
                    AsTracking = true,
                    Predicate = i => i.Id == command.IngredientId
                },
                cancellationToken: cancellationToken);

            if (ingredient is null)
            {
                logger.LogWarning("DeleteIngredient failed: ingredient {IngredientId} not found", command.IngredientId);
                result.AddError(IngredientErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineIngredientRepository.AnyAsync(
                predicate: mi => mi.IngredientId == command.IngredientId,
                cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteIngredient blocked: ingredient {IngredientId} is used by medicines", command.IngredientId);
                result.AddError(IngredientErrors.InUse);
                return result;
            }

            ingredientRepository.Remove(ingredient);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Ingredient {IngredientId} ({Name}) deleted", ingredient.Id, ingredient.Name);

            return result;
        }
    }
}
