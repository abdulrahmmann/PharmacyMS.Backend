using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.DeleteMedicine
{
    public sealed class DeleteMedicineCommandHandler(
        ICoreRepository<Medicine> medicineRepository,
        ICoreRepository<MedicineBatch> medicineBatchRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        ILogger<DeleteMedicineCommandHandler> logger
        ) : ICommandHandler<DeleteMedicineCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteMedicineCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteMedicineCommandHandler is called with param MedicineId: {MedicineId}", command.MedicineId);

            var result = new ServiceOperationResult();

            if (command.MedicineId <= 0)
            {
                logger.LogWarning("DeleteMedicine validation failed: invalid MedicineId {MedicineId}", command.MedicineId);
                result.AddError(Error.Validation("Medicine.Id", "Medicine id must be greater than 0."));
                return result;
            }

            var medicine = await medicineRepository.GetSingleAsync(
                options: new QueryOptions<Medicine>
                {
                    AsTracking = true,
                    Predicate = m => m.Id == command.MedicineId
                },
                cancellationToken: cancellationToken);

            if (medicine is null)
            {
                logger.LogWarning("DeleteMedicine failed: medicine {MedicineId} not found", command.MedicineId);
                result.AddError(MedicineErrors.NotFound);
                return result;
            }

            var hasBatches = await medicineBatchRepository.AnyAsync(
                predicate: b => b.MedicineId == command.MedicineId,
                cancellationToken: cancellationToken);

            if (hasBatches)
            {
                logger.LogWarning("DeleteMedicine blocked: medicine {MedicineId} has batches", command.MedicineId);
                result.AddError(MedicineErrors.HasBatches);
                return result;
            }

            medicineRepository.Remove(medicine);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            await medicineCacheService.RemoveLookupAsync(cancellationToken);

            logger.LogInformation("Medicine {MedicineId} ({Name}) deleted", medicine.Id, medicine.Name);

            return result;
        }
    }
}
