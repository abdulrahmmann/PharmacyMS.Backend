using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.DosageForms.Commands.DeleteDosageForm
{
    public sealed class DeleteDosageFormCommandHandler(
        ICoreRepository<DosageForm> dosageFormRepository,
        ICoreRepository<Medicine> medicineRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteDosageFormCommandHandler> logger
        ) : ICommandHandler<DeleteDosageFormCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteDosageFormCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteDosageFormCommandHandler is called with DosageFormId: {DosageFormId}", command.DosageFormId);

            var result = new ServiceOperationResult();

            if (command.DosageFormId <= 0)
            {
                logger.LogWarning("DeleteDosageForm validation failed: invalid DosageFormId {DosageFormId}", command.DosageFormId);
                result.AddError(Error.Validation("DosageForm.Id", "Dosage form id must be greater than 0."));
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
                logger.LogWarning("DeleteDosageForm failed: dosage form {DosageFormId} not found", command.DosageFormId);
                result.AddError(DosageFormErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineRepository.AnyAsync(
                predicate: m => m.DosageFormId == command.DosageFormId,
                cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteDosageForm blocked: dosage form {DosageFormId} has medicines", command.DosageFormId);
                result.AddError(DosageFormErrors.InUse);
                return result;
            }

            dosageFormRepository.Remove(dosageForm);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Dosage form {DosageFormId} ({Name}) deleted", dosageForm.Id, dosageForm.Name);

            return result;
        }
    }
}
