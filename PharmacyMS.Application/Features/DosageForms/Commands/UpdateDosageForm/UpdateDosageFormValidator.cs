using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.DosageForms.Commands.UpdateDosageForm
{
    public sealed class UpdateDosageFormValidator : AbstractValidator<UpdateDosageFormRequest>
    {
        public UpdateDosageFormValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(DosageFormErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
