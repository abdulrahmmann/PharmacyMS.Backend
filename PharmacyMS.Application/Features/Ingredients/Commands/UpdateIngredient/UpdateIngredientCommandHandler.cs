using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Ingredients.Commands.UpdateIngredient
{
    public sealed class UpdateIngredientCommandHandler(
        ICoreRepository<Ingredient> ingredientRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateIngredientRequest> validator,
        ILogger<UpdateIngredientCommandHandler> logger
        ) : ICommandHandler<UpdateIngredientCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateIngredientCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateIngredientRequest;

            logger.LogDebug("UpdateIngredientCommandHandler is called with IngredientId: {IngredientId}", command.IngredientId);

            var result = new ServiceOperationResult();

            if (command.IngredientId <= 0)
            {
                logger.LogWarning("UpdateIngredient validation failed: invalid IngredientId {IngredientId}", command.IngredientId);
                result.AddError(Error.Validation("Ingredient.Id", "Ingredient id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateIngredient validation failed for IngredientId {IngredientId}: {Errors}", command.IngredientId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Ingredient.{e.PropertyName}", e.ErrorMessage)));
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
                logger.LogWarning("UpdateIngredient failed: ingredient {IngredientId} not found", command.IngredientId);
                result.AddError(IngredientErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await ingredientRepository.AnyAsync(
                predicate: i => i.Name == name && i.Id != command.IngredientId,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("UpdateIngredient failed: name {Name} already exists", name);
                result.AddError(IngredientErrors.NameDuplicate);
                return result;
            }

            ingredient.Name = name;
            ingredient.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Ingredient {IngredientId} updated", ingredient.Id);

            return result;
        }
    }
}
