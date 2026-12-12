using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.UpdateMedicineCategory
{
    public sealed class UpdateMedicineCategoryCommandHandler(
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ICoreRepository<Medicine> medicineRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateMedicineCategoryRequest> validator,
        ILogger<UpdateMedicineCategoryCommandHandler> logger
        ) : ICommandHandler<UpdateMedicineCategoryCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateMedicineCategoryCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateMedicineCategoryRequest;

            logger.LogDebug("UpdateMedicineCategoryCommandHandler is called with MedicineCategoryId: {MedicineCategoryId}", command.MedicineCategoryId);

            var result = new ServiceOperationResult();

            if (command.MedicineCategoryId <= 0)
            {
                logger.LogWarning("UpdateMedicineCategory validation failed: invalid MedicineCategoryId {MedicineCategoryId}", command.MedicineCategoryId);
                result.AddError(Error.Validation("MedicineCategory.Id", "Medicine category id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateMedicineCategory validation failed for MedicineCategoryId {MedicineCategoryId}: {Errors}", command.MedicineCategoryId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineCategory.{e.PropertyName}", e.ErrorMessage)));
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
                logger.LogWarning("UpdateMedicineCategory failed: medicine category {MedicineCategoryId} not found", command.MedicineCategoryId);
                result.AddError(MedicineCategoryErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var existMedicineCategory = await medicineCategoryRepository.AnyAsync(t => t.Name == name && t.Id != command.MedicineCategoryId, cancellationToken: cancellationToken);

            if (existMedicineCategory)
            {
                logger.LogWarning("UpdateMedicineCategory failed: name {Name} already exists", name);
                result.AddError(MedicineCategoryErrors.NameDuplicate);
                return result;
            }

            var nameChanged = !string.Equals(medicineCategory.Name, name, StringComparison.Ordinal);

            medicineCategory.Name = name;
            medicineCategory.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            medicineCategory.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (nameChanged)
                await InvalidateMedicinesOfCategoryAsync(medicineCategory.Id, cancellationToken);

            logger.LogInformation("Medicine category {MedicineCategoryId} updated", medicineCategory.Id);

            return result;
        }

        #region Private Methods
        private async Task InvalidateMedicinesOfCategoryAsync(int medicineCategoryId, CancellationToken cancellationToken)
        {
            var medicineIds = await medicineRepository.GetListAsync(
                selector: m => m.Id,
                options: new QueryOptions<Medicine>
                {
                    Predicate = m => m.MedicineCategoryId == medicineCategoryId
                },
                cancellationToken: cancellationToken);

            if (medicineIds.Count == 0) return;

            foreach (var medicineId in medicineIds)
                await medicineCacheService.RemoveAsync(medicineId, cancellationToken);

            await medicineCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Cleared {Count} cached medicines after renaming medicine category {MedicineCategoryId}", medicineIds.Count, medicineCategoryId);
        }
        #endregion
    }
}
