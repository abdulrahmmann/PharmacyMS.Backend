using FluentValidation;

namespace PharmacyMS.Application.Features.Authentication.Commands.ChangePassword
{
    public sealed class ChangePasswordValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty()
                .NotNull();

            RuleFor(x => x.NewPassword)
                .NotEmpty()
                .NotNull()
                .MinimumLength(8)
                .MaximumLength(128)
                .NotEqual(x => x.CurrentPassword)
                .WithMessage("New password must be different from the current password.");

            RuleFor(x => x.ConfirmNewPassword)
                .Equal(x => x.NewPassword)
                .WithMessage("Passwords do not match.");
        }
    }
}