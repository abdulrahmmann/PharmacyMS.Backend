using FluentValidation;

namespace PharmacyMS.Application.Features.Authentication.Commands.Register
{
    public sealed class RegisterValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .MaximumLength(128);

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20)
                .Matches(@"^\+?[0-9]+$")
                .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));

            RuleFor(x => x.Gender)
                .IsInEnum();

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18)))
                .WithMessage("Employee must be at least 18 years old.")
                .When(x => x.DateOfBirth.HasValue);

            RuleFor(x => x.NationalId)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Address)
                .NotNull();

            When(x => x.Address is not null, () =>
            {
                RuleFor(x => x.Address.Country).NotEmpty().MaximumLength(100);
                RuleFor(x => x.Address.City).NotEmpty().MaximumLength(100);
                RuleFor(x => x.Address.Street).NotEmpty().MaximumLength(250);
            });

            RuleFor(x => x.UserTypeId)
                .GreaterThan(0);

            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .When(x => x.BranchId.HasValue);
        }
    }
}
