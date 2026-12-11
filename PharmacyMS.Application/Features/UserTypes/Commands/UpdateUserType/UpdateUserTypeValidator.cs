using FluentValidation;

namespace PharmacyMS.Application.Features.UserTypes.Commands.UpdateUserType
{
    public sealed class UpdateUserTypeValidator : AbstractValidator<UpdateUserTypeRequest>
    {
        public UpdateUserTypeValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.ImageUrl)
                .MaximumLength(500)
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .WithMessage("Image URL must be a valid absolute URL.")
                .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
        }
    }
}
