using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.RestoreMedicineType
{
    public sealed class RestoreMedicineTypeCommandHandler(
        ICoreRepository<MedicineType> medicineTypeRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreMedicineTypeCommandHandler> logger
        ) : ICommandHandler<RestoreMedicineTypeCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreMedicineTypeCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreMedicineTypeCommandHandler is called with MedicineTypeId: {MedicineTypeId}", command.MedicineTypeId);

            var result = new ServiceOperationResult();

            if (command.MedicineTypeId <= 0)
            {
                logger.LogWarning("RestoreMedicineType validation failed: invalid MedicineTypeId {MedicineTypeId}", command.MedicineTypeId);
                result.AddError(Error.Validation("MedicineType.Id", "Medicine type id must be greater than 0."));
                return result;
            }

            var medicineType = await medicineTypeRepository.GetSingleAsync(
                options: new QueryOptions<MedicineType>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = t => t.Id == command.MedicineTypeId && t.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (medicineType is null)
            {
                logger.LogWarning("RestoreMedicineType failed: deleted medicine type {MedicineTypeId} not found", command.MedicineTypeId);
                result.AddError(MedicineTypeErrors.NotFound);
                return result;
            }

            var nameExists = await medicineTypeRepository.AnyAsync(
                predicate: t => t.Name == medicineType.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreMedicineType failed: name {Name} is now used by another medicine type", medicineType.Name);
                result.AddError(MedicineTypeErrors.NameDuplicate);
                return result;
            }

            medicineType.SoftDeletedOn = null;
            medicineType.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine type {MedicineTypeId} ({Name}) restored", medicineType.Id, medicineType.Name);

            return result;
        }
    }
}
