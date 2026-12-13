using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Ingredients.Commands.UpdateIngredient
{
    public sealed record UpdateIngredientCommand(int IngredientId, UpdateIngredientRequest UpdateIngredientRequest) : ICommand;
}
