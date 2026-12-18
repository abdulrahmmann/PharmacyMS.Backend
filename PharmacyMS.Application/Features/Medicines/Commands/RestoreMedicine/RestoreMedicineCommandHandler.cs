using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.RestoreMedicine
{
    public sealed class RestoreMedicineCommandHandler(
        ICoreRepository<Medicine> medicineRepository,
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ICoreRepository<MedicineType> medicineTypeRepository,
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ICoreRepository<DosageForm> dosageFormRepository,
        ICoreRepository<Manufacturer> manufacturerRepository,
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        ILogger<RestoreMedicineCommandHandler> logger
        ) : ICommandHandler<RestoreMedicineCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreMedicineCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreMedicineCommandHandler is called with param MedicineId: {MedicineId}", command.MedicineId);

            var result = new ServiceOperationResult();

            if (command.MedicineId <= 0)
            {
                logger.LogWarning("RestoreMedicine validation failed: invalid MedicineId {MedicineId}", command.MedicineId);
                result.AddError(Error.Validation("Medicine.Id", "Medicine id must be greater than 0."));
                return result;
            }

            var medicine = await medicineRepository.GetSingleAsync(
                options: new QueryOptions<Medicine>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = m => m.Id == command.MedicineId && m.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (medicine is null)
            {
                logger.LogWarning("RestoreMedicine failed: deleted medicine {MedicineId} not found", command.MedicineId);
                result.AddError(MedicineErrors.NotFound);
                return result;
            }

            var restoreErrors = await ValidateRestoreAsync(medicine, cancellationToken);

            if (restoreErrors.Count > 0)
            {
                logger.LogWarning("RestoreMedicine failed for medicine {MedicineId}: {Errors}", medicine.Id, string.Join(", ", restoreErrors.Select(e => e.Code)));
                result.AddErrors(restoreErrors);
                return result;
            }

            medicine.SoftDeletedOn = null;
            medicine.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await medicineCacheService.RemoveLookupAsync(cancellationToken);

            logger.LogInformation("Medicine {MedicineId} ({Name}) restored", medicine.Id, medicine.Name);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateRestoreAsync(Medicine medicine, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            var nameExists = await medicineRepository.AnyAsync(
                predicate: m => m.Name == medicine.Name, cancellationToken: cancellationToken);
            if (nameExists)
                errors.Add(MedicineErrors.NameDuplicate);

            var skuExists = await medicineRepository.AnyAsync(
                predicate: m => m.Sku == medicine.Sku, cancellationToken: cancellationToken);
            if (skuExists)
                errors.Add(MedicineErrors.SkuDuplicate);

            var categoryExists = await medicineCategoryRepository.AnyAsync(
                predicate: c => c.Id == medicine.MedicineCategoryId, cancellationToken: cancellationToken);
            if (!categoryExists)
                errors.Add(MedicineErrors.LookupNotFound("MedicineCategory"));

            var typeExists = await medicineTypeRepository.AnyAsync(
                predicate: t => t.Id == medicine.MedicineTypeId, cancellationToken: cancellationToken);
            if (!typeExists)
                errors.Add(MedicineErrors.LookupNotFound("MedicineType"));

            var brandExists = await medicineBrandRepository.AnyAsync(
                predicate: b => b.Id == medicine.MedicineBrandId, cancellationToken: cancellationToken);
            if (!brandExists)
                errors.Add(MedicineErrors.LookupNotFound("MedicineBrand"));

            var dosageFormExists = await dosageFormRepository.AnyAsync(
                predicate: d => d.Id == medicine.DosageFormId, cancellationToken: cancellationToken);
            if (!dosageFormExists)
                errors.Add(MedicineErrors.LookupNotFound("DosageForm"));

            var manufacturerExists = await manufacturerRepository.AnyAsync(
                predicate: m => m.Id == medicine.ManufacturerId, cancellationToken: cancellationToken);
            if (!manufacturerExists)
                errors.Add(MedicineErrors.LookupNotFound("Manufacturer"));

            var baseUnitExists = await medicineUnitRepository.AnyAsync(
                predicate: u => u.Id == medicine.BaseUnitId, cancellationToken: cancellationToken);
            if (!baseUnitExists)
                errors.Add(MedicineErrors.BaseUnitNotFound);

            return errors;
        }
        #endregion
    }
}
