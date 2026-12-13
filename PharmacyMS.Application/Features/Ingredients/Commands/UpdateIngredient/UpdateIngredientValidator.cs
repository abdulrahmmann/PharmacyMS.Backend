using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Ingredients.Commands.UpdateIngredient
{
    public sealed class UpdateIngredientValidator : AbstractValidator<UpdateIngredientRequest>
    {
        public UpdateIngredientValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(IngredientErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
