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

namespace PharmacyMS.Application.Features.DosageForms.Commands.UpdateDosageForm
{
    public sealed class UpdateDosageFormCommandHandler(
        ICoreRepository<DosageForm> dosageFormRepository,
        ICoreRepository<Medicine> medicineRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateDosageFormRequest> validator,
        ILogger<UpdateDosageFormCommandHandler> logger
        ) : ICommandHandler<UpdateDosageFormCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateDosageFormCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateDosageFormRequest;

            logger.LogDebug("UpdateDosageFormCommandHandler is called with DosageFormId: {DosageFormId}", command.DosageFormId);

            var result = new ServiceOperationResult();

            if (command.DosageFormId <= 0)
            {
                logger.LogWarning("UpdateDosageForm validation failed: invalid DosageFormId {DosageFormId}", command.DosageFormId);
                result.AddError(Error.Validation("DosageForm.Id", "Dosage form id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateDosageForm validation failed for DosageFormId {DosageFormId}: {Errors}", command.DosageFormId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"DosageForm.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var dosageForm = await dosageFormRepository.GetSingleAsync(
                options: new QueryOptions<DosageForm>
                {
                    AsTracking = true,
                    Predicate = d => d.Id == command.DosageFormId
                },
                cancellationToken: cancellationToken);

            if (dosageForm is null)
            {
                logger.LogWarning("UpdateDosageForm failed: dosage form {DosageFormId} not found", command.DosageFormId);
                result.AddError(DosageFormErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await dosageFormRepository.AnyAsync(
                predicate: d => d.Name == name && d.Id != command.DosageFormId,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("UpdateDosageForm failed: name {Name} already exists", name);
                result.AddError(DosageFormErrors.NameDuplicate);
                return result;
            }

            var nameChanged = !string.Equals(dosageForm.Name, name, StringComparison.Ordinal);

            dosageForm.Name = name;
            dosageForm.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (nameChanged)
                await InvalidateMedicinesOfDosageFormAsync(dosageForm.Id, cancellationToken);

            logger.LogInformation("Dosage form {DosageFormId} updated", dosageForm.Id);

            return result;
        }

        #region Private Methods
        private async Task InvalidateMedicinesOfDosageFormAsync(int dosageFormId, CancellationToken cancellationToken)
        {
            var medicineIds = await medicineRepository.GetListAsync(
                selector: m => m.Id,
                options: new QueryOptions<Medicine>
                {
                    Predicate = m => m.DosageFormId == dosageFormId
                },
                cancellationToken: cancellationToken);

            if (medicineIds.Count == 0)
                return;

            foreach (var medicineId in medicineIds)
                await medicineCacheService.RemoveAsync(medicineId, cancellationToken);

            await medicineCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Cleared {Count} cached medicines after renaming dosage form {DosageFormId}", medicineIds.Count, dosageFormId);
        }
        #endregion
    }
}
