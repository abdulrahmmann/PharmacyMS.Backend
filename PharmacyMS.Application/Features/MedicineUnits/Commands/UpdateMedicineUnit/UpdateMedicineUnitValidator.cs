using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.UpdateMedicineUnit
{
    public sealed class UpdateMedicineUnitValidator : AbstractValidator<UpdateMedicineUnitRequest>
    {
        public UpdateMedicineUnitValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(MedicineUnitErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
