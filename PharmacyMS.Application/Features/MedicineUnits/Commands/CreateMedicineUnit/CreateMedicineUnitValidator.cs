using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.CreateMedicineUnit
{
    public sealed class CreateMedicineUnitValidator : AbstractValidator<CreateMedicineUnitRequest>
    {
        public CreateMedicineUnitValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(MedicineUnitErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
