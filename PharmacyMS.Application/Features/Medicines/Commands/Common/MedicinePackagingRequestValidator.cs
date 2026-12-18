using FluentValidation;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.Common
{
    public sealed class MedicinePackagingRequestValidator : AbstractValidator<MedicinePackagingRequest>
    {
        public MedicinePackagingRequestValidator()
        {
            RuleFor(x => x.MedicineUnitId)
                .GreaterThan(0);

            RuleFor(x => x.QuantityInBaseUnit)
                .GreaterThan(0).WithMessage(MedicinePackagingErrors.QuantityInvalid.Message);

            RuleFor(x => x.SellingPrice)
                .GreaterThan(0).WithMessage(MedicinePackagingErrors.PriceInvalid.Message)
                .PrecisionScale(18, 2, ignoreTrailingZeros: true);

            RuleForEach(x => x.Barcodes)
                .NotEmpty().WithMessage(MedicineBarcodeErrors.BarcodeRequired.Message)
                .MaximumLength(50);
        }
    }
}
