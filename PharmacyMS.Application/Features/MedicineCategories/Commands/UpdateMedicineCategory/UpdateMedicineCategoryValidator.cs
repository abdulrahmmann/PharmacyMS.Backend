using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.UpdateMedicineCategory
{
    public sealed class UpdateMedicineCategoryValidator : AbstractValidator<UpdateMedicineCategoryRequest>
    {
        public UpdateMedicineCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(MedicineCategoryErrors.NameRequired.Message)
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
