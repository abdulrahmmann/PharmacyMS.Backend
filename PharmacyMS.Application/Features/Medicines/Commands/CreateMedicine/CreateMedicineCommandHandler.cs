using FluentValidation;
using Mapster;
using Mediator;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public class CreateMedicineCommandHandler(
         IUnitOfWork unitOfWork,
        ICoreRepository<Medicine> medicineRepository,
        ICoreRepository<MedicineCategory> categoryRepository,
        ICoreRepository<MedicineType> typeRepository,
        ICoreRepository<MedicineBrand> brandRepository,
        ICoreRepository<MedicineUnit> unitRepository,
        ICoreRepository<DosageForm> dosageFormRepository,
        ICoreRepository<Manufacturer> manufacturerRepository,
        IValidator<CreateMedicineRequest> validator
        ) : ICommandHandler<CreateMedicineCommand, ServiceOperationResult>
    {
        public async ValueTask<ServiceOperationResult> Handle(CreateMedicineCommand command, CancellationToken cancellationToken)
        {
            var result = new ServiceOperationResult();

            var request = command.MedicineRequest;

            var validation = await validator.ValidateAsync(request, cancellationToken);

            if (!validation.IsValid)
            {
                result.AddErrors(validation.Errors.Select(e => Error.Validation($"Medicine.{e.PropertyName}", e.ErrorMessage));
                return result;
            }

            var errors = await ValidateBusinessRulesAsync(request, cancellationToken);

            if (errors.Count > 0)
            {
                result.AddErrors(errors);
                return result;
            }

            var medicine = request.Adapt<Medicine>();
            medicine.ActivationOn = DateTimeOffset.UtcNow;

            await medicineRepository.AddAsync(medicine, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(CreateMedicineRequest request, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await medicineRepository.AnyAsync(m => m.Sku == request.Sku, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.SkuAlreadyExists);

            if (!await categoryRepository.AnyAsync(x => x.Id == request.MedicineCategoryId, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.LookupNotFound("Category"));

            if (!await typeRepository.AnyAsync(x => x.Id == request.MedicineTypeId, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.LookupNotFound("Type"));

            if (!await brandRepository.AnyAsync(x => x.Id == request.MedicineBrandId, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.LookupNotFound("Brand"));

            if (!await unitRepository.AnyAsync(x => x.Id == request.BaseUnitId, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.LookupNotFound("Unit"));

            if (!await dosageFormRepository.AnyAsync(x => x.Id == request.DosageFormId, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.LookupNotFound("DosageForm"));

            if (!await manufacturerRepository.AnyAsync(x => x.Id == request.ManufacturerId, cancellationToken: cancellationToken))
                errors.Add(MedicineErrors.LookupNotFound("Manufacturer"));

            return errors;
        }
        #endregion
    }
}