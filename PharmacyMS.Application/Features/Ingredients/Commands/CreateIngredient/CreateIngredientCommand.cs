using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Ingredients.Commands.CreateIngredient
{
    public sealed record CreateIngredientCommand(CreateIngredientRequest CreateIngredientRequest) : ICommand<int>;
}
