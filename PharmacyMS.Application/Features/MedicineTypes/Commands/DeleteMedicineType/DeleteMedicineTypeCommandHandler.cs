using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.DeleteMedicineType
{
    public sealed class DeleteMedicineTypeCommandHandler(
        ICoreRepository<MedicineType> medicineTypeRepository,
        ICoreRepository<Medicine> medicineRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteMedicineTypeCommandHandler> logger
        ) : ICommandHandler<DeleteMedicineTypeCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteMedicineTypeCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteMedicineTypeCommandHandler is called with MedicineTypeId: {MedicineTypeId}", command.MedicineTypeId);

            var result = new ServiceOperationResult();

            if (command.MedicineTypeId <= 0)
            {
                logger.LogWarning("DeleteMedicineType validation failed: invalid MedicineTypeId {MedicineTypeId}", command.MedicineTypeId);
                result.AddError(Error.Validation("MedicineType.Id", "Medicine type id must be greater than 0."));
                return result;
            }

            var medicineType = await medicineTypeRepository.GetSingleAsync(
                options: new QueryOptions<MedicineType>
                {
                    AsTracking = true,
                    Predicate = t => t.Id == command.MedicineTypeId
                },
                cancellationToken: cancellationToken);

            if (medicineType is null)
            {
                logger.LogWarning("DeleteMedicineType failed: medicine type {MedicineTypeId} not found", command.MedicineTypeId);
                result.AddError(MedicineTypeErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineRepository.AnyAsync(m => m.MedicineTypeId == command.MedicineTypeId, cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteMedicineType blocked: medicine type {MedicineTypeId} has medicines", command.MedicineTypeId);
                result.AddError(MedicineTypeErrors.InUse);
                return result;
            }

            medicineTypeRepository.Remove(medicineType);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine type {MedicineTypeId} ({Name}) deleted", medicineType.Id, medicineType.Name);

            return result;
        }
    }
}
