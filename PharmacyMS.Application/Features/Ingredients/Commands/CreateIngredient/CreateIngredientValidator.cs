using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Ingredients.Commands.CreateIngredient
{
    public sealed class CreateIngredientValidator : AbstractValidator<CreateIngredientRequest>
    {
        public CreateIngredientValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(IngredientErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
