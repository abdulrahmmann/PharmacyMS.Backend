using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Ingredients.Commands.RestoreIngredient
{
    public sealed record RestoreIngredientCommand(int IngredientId) : ICommand;
}
