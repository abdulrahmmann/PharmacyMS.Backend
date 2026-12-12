using FluentValidation;
using PharmacyMS.Application.Common.Validators;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.CreateManufacturer
{
    public sealed class CreateManufacturerValidator : AbstractValidator<CreateManufacturerRequest>
    {
        public CreateManufacturerValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(ManufacturerErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.Address!)
                .SetValidator(new AddressValidator())
                .When(x => x.Address is not null);

            RuleFor(x => x.ContactInfo)
                .NotNull().WithMessage(ManufacturerErrors.ContactInfoRequired.Message)
                .SetValidator(new ContactInfoValidator());
        }
    }
}
