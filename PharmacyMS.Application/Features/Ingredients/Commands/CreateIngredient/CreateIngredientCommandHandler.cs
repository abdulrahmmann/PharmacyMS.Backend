using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Ingredients.Commands.CreateIngredient
{
    public sealed class CreateIngredientCommandHandler(
        ICoreRepository<Ingredient> ingredientRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateIngredientRequest> validator,
        ILogger<CreateIngredientCommandHandler> logger
        ) : ICommandHandler<CreateIngredientCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateIngredientCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateIngredientRequest;

            logger.LogDebug("CreateIngredientCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateIngredient validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Ingredient.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await ingredientRepository.AnyAsync(
                predicate: i => i.Name == name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("CreateIngredient failed: name {Name} already exists", name);
                result.AddError(IngredientErrors.NameDuplicate);
                return result;
            }

            var ingredient = new Ingredient
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
            };

            await ingredientRepository.AddAsync(ingredient, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Ingredient {IngredientId} ({Name}) created", ingredient.Id, ingredient.Name);

            result.Result = ingredient.Id;
            return result;
        }
    }
}
