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

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.UpdateMedicineType
{
    public sealed class UpdateMedicineTypeCommandHandler(
        ICoreRepository<MedicineType> medicineTypeRepository,
        ICoreRepository<Medicine> medicineRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateMedicineTypeRequest> validator,
        ILogger<UpdateMedicineTypeCommandHandler> logger
        ) : ICommandHandler<UpdateMedicineTypeCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateMedicineTypeCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateMedicineTypeRequest;

            logger.LogDebug("UpdateMedicineTypeCommandHandler is called with MedicineTypeId: {MedicineTypeId}", command.MedicineTypeId);

            var result = new ServiceOperationResult();

            if (command.MedicineTypeId <= 0)
            {
                logger.LogWarning("UpdateMedicineType validation failed: invalid MedicineTypeId {MedicineTypeId}", command.MedicineTypeId);
                result.AddError(Error.Validation("MedicineType.Id", "Medicine type id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateMedicineType validation failed for MedicineTypeId {MedicineTypeId}: {Errors}", command.MedicineTypeId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineType.{e.PropertyName}", e.ErrorMessage)));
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
                logger.LogWarning("UpdateMedicineType failed: medicine type {MedicineTypeId} not found", command.MedicineTypeId);
                result.AddError(MedicineTypeErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var existMedicineType = await medicineTypeRepository.AnyAsync(t => t.Name == name && t.Id != command.MedicineTypeId, cancellationToken: cancellationToken);

            if (existMedicineType)
            {
                logger.LogWarning("UpdateMedicineType failed: name {Name} already exists", name);
                result.AddError(MedicineTypeErrors.NameDuplicate);
                return result;
            }

            var nameChanged = !string.Equals(medicineType.Name, name, StringComparison.Ordinal);

            medicineType.Name = name;
            medicineType.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            medicineType.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (nameChanged)
                await InvalidateMedicinesOfTypeAsync(medicineType.Id, cancellationToken);

            logger.LogInformation("Medicine type {MedicineTypeId} updated", medicineType.Id);

            return result;
        }

        #region Private Methods
        private async Task InvalidateMedicinesOfTypeAsync(int medicineTypeId, CancellationToken cancellationToken)
        {
            var medicineIds = await medicineRepository.GetListAsync(
                selector: m => m.Id,
                options: new QueryOptions<Medicine> { Predicate = m => m.MedicineTypeId == medicineTypeId },
                cancellationToken: cancellationToken);

            if (medicineIds.Count == 0) return;

            foreach (var medicineId in medicineIds)
                await medicineCacheService.RemoveAsync(medicineId, cancellationToken);

            await medicineCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Cleared {Count} cached medicines after renaming medicine type {MedicineTypeId}", medicineIds.Count, medicineTypeId);
        }
        #endregion
    }
}
