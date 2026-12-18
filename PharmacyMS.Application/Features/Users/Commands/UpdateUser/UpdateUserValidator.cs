using FluentValidation;

namespace PharmacyMS.Application.Features.Users.Commands.UpdateUser
{
    public sealed class UpdateUserValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(200);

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

            RuleFor(x => x.HireDate)
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Hire date cannot be in the future.");

            RuleFor(x => x.TerminationDate)
                .GreaterThanOrEqualTo(x => x.HireDate)
                .WithMessage("Termination date cannot be before hire date.")
                .When(x => x.TerminationDate.HasValue);

            RuleFor(x => x.ProfileImageUrl)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.ProfileImageUrl));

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

            RuleFor(x => x.RoleId)
                .GreaterThan(0);
        }
    }
}
