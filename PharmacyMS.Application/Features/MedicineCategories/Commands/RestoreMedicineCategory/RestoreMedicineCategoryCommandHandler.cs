using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.RestoreMedicineCategory
{
    public sealed class RestoreMedicineCategoryCommandHandler(
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreMedicineCategoryCommandHandler> logger
        ) : ICommandHandler<RestoreMedicineCategoryCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreMedicineCategoryCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreMedicineCategoryCommandHandler is called with param MedicineCategoryId: {MedicineCategoryId}", command.MedicineCategoryId);

            var result = new ServiceOperationResult();

            if (command.MedicineCategoryId <= 0)
            {
                logger.LogWarning("RestoreMedicineCategory validation failed: invalid MedicineCategoryId {MedicineCategoryId}", command.MedicineCategoryId);
                result.AddError(Error.Validation("MedicineCategory.Id", "Medicine category id must be greater than 0."));
                return result;
            }

            var medicineCategory = await medicineCategoryRepository.GetSingleAsync(
                options: new QueryOptions<MedicineCategory>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = t => t.Id == command.MedicineCategoryId && t.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (medicineCategory is null)
            {
                logger.LogWarning("RestoreMedicineCategory failed: deleted medicine category {MedicineCategoryId} not found", command.MedicineCategoryId);
                result.AddError(MedicineCategoryErrors.NotFound);
                return result;
            }

            var nameExists = await medicineCategoryRepository.AnyAsync(
                predicate: t => t.Name == medicineCategory.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreMedicineCategory failed: name {Name} is now used by another medicine category", medicineCategory.Name);
                result.AddError(MedicineCategoryErrors.NameDuplicate);
                return result;
            }

            medicineCategory.SoftDeletedOn = null;
            medicineCategory.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine category {MedicineCategoryId} ({Name}) restored", medicineCategory.Id, medicineCategory.Name);

            return result;
        }
    }
}
