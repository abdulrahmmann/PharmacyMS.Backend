using FluentValidation;
using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Common.Validators
{
    public sealed class ContactInfoValidator : AbstractValidator<ContactInfo>
    {
        public ContactInfoValidator()
        {
            RuleFor(x => x.Phone)
                .NotEmpty()
                .MaximumLength(20)
                .Matches(@"^\+?[0-9]+$").WithMessage("Phone must contain digits only, optionally starting with +.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);
        }
    }
}
