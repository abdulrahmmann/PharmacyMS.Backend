using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Ingredients.Commands.DeleteIngredient
{
    public sealed record DeleteIngredientCommand(int IngredientId) : ICommand;
}
