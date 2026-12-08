using FluentValidation;

namespace PharmacyMS.Application.Features.Authentication.Commands.Login
{
    public sealed class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .NotNull()
                .MaximumLength(128);

            RuleFor(x => x.Password)
                .NotEmpty()
                .NotNull()
                .MaximumLength(128);
        }
    }
}
