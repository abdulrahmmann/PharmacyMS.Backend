using FluentValidation;
using PharmacyMS.Application.Features.Medicines.Commands.Common;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public sealed class CreateMedicineValidator : MedicineRequestValidator<CreateMedicineRequest>
    {
        public CreateMedicineValidator()
        {
            RuleForEach(x => x.MedicinePackagings)
                .Must(p => p.Id is null)
                .WithMessage(MedicineErrors.PackagingIdNotAllowed.Message);
        }
    }
}
