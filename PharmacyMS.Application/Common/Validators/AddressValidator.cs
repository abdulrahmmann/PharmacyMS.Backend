using FluentValidation;
using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Common.Validators
{
    public sealed class AddressValidator : AbstractValidator<Address>
    {
        public AddressValidator()
        {
            RuleFor(x => x.Country)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.City)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Street)
                .NotEmpty()
                .MaximumLength(250);

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90m, 90m)
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180m, 180m)
                .When(x => x.Longitude.HasValue);

            RuleFor(x => x)
                .Must(a => a.Latitude.HasValue == a.Longitude.HasValue)
                .WithMessage("Latitude and longitude must be provided together.");
        }
    }
}
