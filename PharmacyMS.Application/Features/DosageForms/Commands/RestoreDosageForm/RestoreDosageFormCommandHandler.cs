using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.DosageForms.Commands.RestoreDosageForm
{
    public sealed class RestoreDosageFormCommandHandler(
        ICoreRepository<DosageForm> dosageFormRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreDosageFormCommandHandler> logger
        ) : ICommandHandler<RestoreDosageFormCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreDosageFormCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreDosageFormCommandHandler is called with DosageFormId: {DosageFormId}", command.DosageFormId);

            var result = new ServiceOperationResult();

            if (command.DosageFormId <= 0)
            {
                logger.LogWarning("RestoreDosageForm validation failed: invalid DosageFormId {DosageFormId}", command.DosageFormId);
                result.AddError(Error.Validation("DosageForm.Id", "Dosage form id must be greater than 0."));
                return result;
            }

            var dosageForm = await dosageFormRepository.GetSingleAsync(
                options: new QueryOptions<DosageForm>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = d => d.Id == command.DosageFormId && d.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (dosageForm is null)
            {
                logger.LogWarning("RestoreDosageForm failed: deleted dosage form {DosageFormId} not found", command.DosageFormId);
                result.AddError(DosageFormErrors.NotFound);
                return result;
            }

            var nameExists = await dosageFormRepository.AnyAsync(
                predicate: d => d.Name == dosageForm.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreDosageForm failed: name {Name} is now used by another dosage form", dosageForm.Name);
                result.AddError(DosageFormErrors.NameDuplicate);
                return result;
            }

            dosageForm.SoftDeletedOn = null;
            dosageForm.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Dosage form {DosageFormId} ({Name}) restored", dosageForm.Id, dosageForm.Name);

            return result;
        }
    }
}
