using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.DeleteMedicineUnit
{
    public sealed class DeleteMedicineUnitCommandHandler(
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        ICoreRepository<Medicine> medicineRepository,
        ICoreRepository<MedicinePackaging> medicinePackagingRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteMedicineUnitCommandHandler> logger
        ) : ICommandHandler<DeleteMedicineUnitCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteMedicineUnitCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteMedicineUnitCommandHandler is called with MedicineUnitId: {MedicineUnitId}", command.MedicineUnitId);

            var result = new ServiceOperationResult();

            if (command.MedicineUnitId <= 0)
            {
                logger.LogWarning("DeleteMedicineUnit validation failed: invalid MedicineUnitId {MedicineUnitId}", command.MedicineUnitId);
                result.AddError(Error.Validation("MedicineUnit.Id", "Medicine unit id must be greater than 0."));
                return result;
            }

            var medicineUnit = await medicineUnitRepository.GetSingleAsync(
                options: new QueryOptions<MedicineUnit>
                {
                    AsTracking = true,
                    Predicate = d => d.Id == command.MedicineUnitId
                },
                cancellationToken: cancellationToken);

            if (medicineUnit is null)
            {
                logger.LogWarning("DeleteMedicineUnit failed: medicine unit {MedicineUnitId} not found", command.MedicineUnitId);
                result.AddError(MedicineUnitErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineRepository.AnyAsync(
                predicate: m => m.BaseUnitId == command.MedicineUnitId,
                cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteMedicineUnit blocked: medicine unit {MedicineUnitId} has medicines", command.MedicineUnitId);
                result.AddError(MedicineUnitErrors.InUse);
                return result;
            }

            var connectedPackagings = await medicinePackagingRepository.AnyAsync(
                predicate: p => p.MedicineUnitId == command.MedicineUnitId,
                cancellationToken: cancellationToken);

            if (connectedPackagings)
            {
                logger.LogWarning("DeleteMedicineUnit blocked: medicine unit {MedicineUnitId} is used in packagings", command.MedicineUnitId);
                result.AddError(MedicineUnitErrors.UsedInPackagings);
                return result;
            }

            medicineUnitRepository.Remove(medicineUnit);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine unit {MedicineUnitId} ({Name}) deleted", medicineUnit.Id, medicineUnit.Name);

            return result;
        }
    }
}
