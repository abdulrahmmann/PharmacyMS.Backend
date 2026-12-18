using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.Common
{
    public abstract class MedicineRequestValidator<TRequest> : AbstractValidator<TRequest>
        where TRequest : IMedicineRequest
    {
        protected MedicineRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(MedicineErrors.NameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.ScientificName)
                .NotEmpty().WithMessage(MedicineErrors.ScientificNameRequired.Message)
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .MaximumLength(1000);

            RuleFor(x => x.Sku)
                .NotEmpty().WithMessage(MedicineErrors.SkuRequired.Message)
                .MaximumLength(50);

            RuleFor(x => x.ImageUrl)
                .MaximumLength(500)
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
                .WithMessage("Image URL must be a valid absolute URL.")
                .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));

            RuleFor(x => x.MedicineCategoryId).GreaterThan(0);
            RuleFor(x => x.MedicineTypeId).GreaterThan(0);
            RuleFor(x => x.MedicineBrandId).GreaterThan(0).WithMessage(MedicineErrors.MedicineBrandRequired.Message);
            RuleFor(x => x.BaseUnitId).GreaterThan(0);
            RuleFor(x => x.DosageFormId).GreaterThan(0);
            RuleFor(x => x.ManufacturerId).GreaterThan(0);

            RuleFor(x => x.MedicinePackagings)
                .NotEmpty().WithMessage(MedicineErrors.PackagingRequired.Message);

            RuleForEach(x => x.MedicinePackagings)
                .SetValidator(new MedicinePackagingRequestValidator());

            RuleFor(x => x.MedicinePackagings)
                .Must(p => p.Count(x => x.IsDefaultSaleUnit) == 1)
                .WithMessage(MedicinePackagingErrors.DefaultSaleUnitRequired.Message)
                .Must(p => p.Count(x => x.IsDefaultPurchaseUnit) == 1)
                .WithMessage(MedicinePackagingErrors.DefaultPurchaseUnitRequired.Message)
                .Must(p => p.Select(x => x.MedicineUnitId).Distinct().Count() == p.Count)
                .WithMessage(MedicinePackagingErrors.UnitDuplicate.Message)
                .Must(HaveUniqueBarcodes)
                .WithMessage(MedicineBarcodeErrors.BarcodeDuplicate.Message)
                .When(x => x.MedicinePackagings is { Count: > 0 });

            RuleFor(x => x)
                .Must(x => x.MedicinePackagings.All(p => p.MedicineUnitId != x.BaseUnitId || p.QuantityInBaseUnit == 1))
                .WithMessage(MedicinePackagingErrors.BaseUnitQuantityInvalid.Message)
                .When(x => x.MedicinePackagings is { Count: > 0 });

            RuleFor(x => x.MedicineIngredients)
                .NotNull();

            RuleForEach(x => x.MedicineIngredients)
                .SetValidator(new MedicineIngredientRequestValidator());

            RuleFor(x => x.MedicineIngredients)
                .Must(i => i.Select(x => x.IngredientId).Distinct().Count() == i.Count)
                .WithMessage(MedicineIngredientErrors.AlreadyAdded.Message)
                .When(x => x.MedicineIngredients is { Count: > 0 });
        }

        #region Private Methods
        private static bool HaveUniqueBarcodes(IReadOnlyCollection<MedicinePackagingRequest> packagings)
        {
            var barcodes = packagings
                .SelectMany(p => p.Barcodes ?? [])
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .Select(b => b.Trim())
                .ToList();

            return barcodes.Distinct(StringComparer.OrdinalIgnoreCase).Count() == barcodes.Count;
        }
        #endregion
    }
}
