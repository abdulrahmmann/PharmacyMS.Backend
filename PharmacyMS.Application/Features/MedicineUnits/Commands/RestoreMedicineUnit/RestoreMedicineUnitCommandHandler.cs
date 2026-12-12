using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.RestoreMedicineUnit
{
    public sealed class RestoreMedicineUnitCommandHandler(
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreMedicineUnitCommandHandler> logger
        ) : ICommandHandler<RestoreMedicineUnitCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreMedicineUnitCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreMedicineUnitCommandHandler is called with MedicineUnitId: {MedicineUnitId}", command.MedicineUnitId);

            var result = new ServiceOperationResult();

            if (command.MedicineUnitId <= 0)
            {
                logger.LogWarning("RestoreMedicineUnit validation failed: invalid MedicineUnitId {MedicineUnitId}", command.MedicineUnitId);
                result.AddError(Error.Validation("MedicineUnit.Id", "Medicine unit id must be greater than 0."));
                return result;
            }

            var medicineUnit = await medicineUnitRepository.GetSingleAsync(
                options: new QueryOptions<MedicineUnit>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = d => d.Id == command.MedicineUnitId && d.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (medicineUnit is null)
            {
                logger.LogWarning("RestoreMedicineUnit failed: deleted medicine unit {MedicineUnitId} not found", command.MedicineUnitId);
                result.AddError(MedicineUnitErrors.NotFound);
                return result;
            }

            var nameExists = await medicineUnitRepository.AnyAsync(
                predicate: d => d.Name == medicineUnit.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreMedicineUnit failed: name {Name} is now used by another medicine unit", medicineUnit.Name);
                result.AddError(MedicineUnitErrors.NameDuplicate);
                return result;
            }

            medicineUnit.SoftDeletedOn = null;
            medicineUnit.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine unit {MedicineUnitId} ({Name}) restored", medicineUnit.Id, medicineUnit.Name);

            return result;
        }
    }
}
