using FluentValidation;
using PharmacyMS.Application.Features.Medicines.Commands.Common;

namespace PharmacyMS.Application.Features.Medicines.Commands.UpdateMedicine
{
    public sealed class UpdateMedicineValidator : MedicineRequestValidator<UpdateMedicineRequest>
    {
        public UpdateMedicineValidator()
        {
            RuleFor(x => x.MedicinePackagings)
                .Must(HaveUniquePackagingIds)
                .WithMessage("Packaging ids must be unique.")
                .When(x => x.MedicinePackagings is { Count: > 0 });
        }

        #region Private Methods
        private static bool HaveUniquePackagingIds(IReadOnlyCollection<MedicinePackagingRequest> packagings)
        {
            var ids = packagings
                .Where(p => p.Id.HasValue)
                .Select(p => p.Id!.Value)
                .ToList();

            return ids.Distinct().Count() == ids.Count;
        }
        #endregion
    }
}
