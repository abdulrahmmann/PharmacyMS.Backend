using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.Common
{
    public sealed class MedicineIngredientRequestValidator : AbstractValidator<MedicineIngredientRequest>
    {
        public MedicineIngredientRequestValidator()
        {
            RuleFor(x => x.IngredientId)
                .GreaterThan(0);

            RuleFor(x => x.Strength)
                .GreaterThan(0).WithMessage(MedicineIngredientErrors.StrengthInvalid.Message)
                .PrecisionScale(18, 4, ignoreTrailingZeros: true);

            RuleFor(x => x.StrengthUnit)
                .NotEmpty().WithMessage(MedicineIngredientErrors.StrengthUnitRequired.Message)
                .MaximumLength(20);
        }
    }
}
