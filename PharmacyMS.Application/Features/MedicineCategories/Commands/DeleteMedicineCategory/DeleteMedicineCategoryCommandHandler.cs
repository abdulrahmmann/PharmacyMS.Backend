using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.DeleteMedicineCategory
{
    public sealed class DeleteMedicineCategoryCommandHandler(
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ICoreRepository<Medicine> medicineRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteMedicineCategoryCommandHandler> logger
        ) : ICommandHandler<DeleteMedicineCategoryCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteMedicineCategoryCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteMedicineCategoryCommandHandler is called with param: MedicineCategoryId: {MedicineCategoryId}", command.MedicineCategoryId);

            var result = new ServiceOperationResult();

            if (command.MedicineCategoryId <= 0)
            {
                logger.LogWarning("DeleteMedicineCategory validation failed: invalid MedicineCategoryId {MedicineCategoryId}", command.MedicineCategoryId);
                result.AddError(Error.Validation("MedicineCategory.Id", "Medicine category id must be greater than 0."));
                return result;
            }

            var medicineCategory = await medicineCategoryRepository.GetSingleAsync(
                options: new QueryOptions<MedicineCategory>
                {
                    AsTracking = true,
                    Predicate = t => t.Id == command.MedicineCategoryId
                },
                cancellationToken: cancellationToken);

            if (medicineCategory is null)
            {
                logger.LogWarning("DeleteMedicineCategory failed: medicine category {MedicineCategoryId} not found", command.MedicineCategoryId);
                result.AddError(MedicineCategoryErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineRepository.AnyAsync(m => m.MedicineCategoryId == command.MedicineCategoryId, cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteMedicineCategory blocked: medicine category {MedicineCategoryId} has medicines", command.MedicineCategoryId);
                result.AddError(MedicineCategoryErrors.InUse);
                return result;
            }

            medicineCategoryRepository.Remove(medicineCategory);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine category {MedicineCategoryId} ({Name}) deleted", medicineCategory.Id, medicineCategory.Name);

            return result;
        }
    }
}
