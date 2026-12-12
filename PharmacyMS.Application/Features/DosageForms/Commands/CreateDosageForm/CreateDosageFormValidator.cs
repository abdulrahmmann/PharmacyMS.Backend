using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.DosageForms.Commands.CreateDosageForm
{
    public sealed class CreateDosageFormValidator : AbstractValidator<CreateDosageFormRequest>
    {
        public CreateDosageFormValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(DosageFormErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
