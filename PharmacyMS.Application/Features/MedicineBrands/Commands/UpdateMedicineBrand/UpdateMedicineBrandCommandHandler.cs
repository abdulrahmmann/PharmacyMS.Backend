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

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.UpdateMedicineBrand
{
    public sealed class UpdateMedicineBrandCommandHandler(
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ICoreRepository<Medicine> medicineRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateMedicineBrandRequest> validator,
        ILogger<UpdateMedicineBrandCommandHandler> logger
        ) : ICommandHandler<UpdateMedicineBrandCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateMedicineBrandCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateMedicineBrandRequest;

            logger.LogDebug("UpdateMedicineBrandCommandHandler is called with MedicineBrandId: {MedicineBrandId}", command.MedicineBrandId);

            var result = new ServiceOperationResult();

            if (command.MedicineBrandId <= 0)
            {
                logger.LogWarning("UpdateMedicineBrand validation failed: invalid MedicineBrandId {MedicineBrandId}", command.MedicineBrandId);
                result.AddError(Error.Validation("MedicineBrand.Id", "Medicine brand id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateMedicineBrand validation failed for MedicineBrandId {MedicineBrandId}: {Errors}", command.MedicineBrandId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineBrand.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var medicineBrand = await medicineBrandRepository.GetSingleAsync(
                options: new QueryOptions<MedicineBrand>
                {
                    AsTracking = true,
                    Predicate = t => t.Id == command.MedicineBrandId
                },
                cancellationToken: cancellationToken);

            if (medicineBrand is null)
            {
                logger.LogWarning("UpdateMedicineBrand failed: medicine brand {MedicineBrandId} not found", command.MedicineBrandId);
                result.AddError(MedicineBrandErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var existMedicineBrand = await medicineBrandRepository.AnyAsync(t => t.Name == name && t.Id != command.MedicineBrandId, cancellationToken: cancellationToken);

            if (existMedicineBrand)
            {
                logger.LogWarning("UpdateMedicineBrand failed: name {Name} already exists", name);
                result.AddError(MedicineBrandErrors.NameDuplicate);
                return result;
            }

            var nameChanged = !string.Equals(medicineBrand.Name, name, StringComparison.Ordinal);

            medicineBrand.Name = name;
            medicineBrand.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            medicineBrand.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (nameChanged)
                await InvalidateMedicinesOfBrandAsync(medicineBrand.Id, cancellationToken);

            logger.LogInformation("Medicine brand {MedicineBrandId} updated", medicineBrand.Id);

            return result;
        }

        #region Private Methods
        private async Task InvalidateMedicinesOfBrandAsync(int medicineBrandId, CancellationToken cancellationToken)
        {
            var medicineIds = await medicineRepository.GetListAsync(
                selector: m => m.Id,
                options: new QueryOptions<Medicine>
                {
                    Predicate = m => m.MedicineBrandId == medicineBrandId
                },
                cancellationToken: cancellationToken);

            if (medicineIds.Count == 0) return;

            foreach (var medicineId in medicineIds)
                await medicineCacheService.RemoveAsync(medicineId, cancellationToken);

            await medicineCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Cleared {Count} cached medicines after renaming medicine brand {MedicineBrandId}", medicineIds.Count, medicineBrandId);
        }
        #endregion
    }
}
