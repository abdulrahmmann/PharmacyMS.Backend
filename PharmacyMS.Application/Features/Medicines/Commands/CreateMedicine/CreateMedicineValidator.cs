using FluentValidation;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public sealed class CreateMedicineValidator : AbstractValidator<CreateMedicineRequest>
    {
        public CreateMedicineValidator()
        {
            RuleFor(x => x.Name).NotNull().MaximumLength(200);
            RuleFor(x => x.ScientificName).NotNull().MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(1000);
            RuleFor(x => x.Sku).NotNull().MaximumLength(50);
            RuleFor(x => x.ImageUrl).MaximumLength(500);
            RuleFor(x => x.MedicineCategoryId).NotNull().GreaterThan(0);
            RuleFor(x => x.MedicineTypeId).NotNull().GreaterThan(0);
            RuleFor(x => x.MedicineBrandId).NotNull().GreaterThan(0);
            RuleFor(x => x.BaseUnitId).NotNull().GreaterThan(0);
            RuleFor(x => x.DosageFormId).NotNull().GreaterThan(0);
            RuleFor(x => x.ManufacturerId).NotNull().GreaterThan(0);
        }
    }
}