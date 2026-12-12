using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.DeleteMedicineBrand
{
    public sealed class DeleteMedicineBrandCommandHandler(
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ICoreRepository<Medicine> medicineRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteMedicineBrandCommandHandler> logger
        ) : ICommandHandler<DeleteMedicineBrandCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteMedicineBrandCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteMedicineBrandCommandHandler is called with MedicineBrandId: {MedicineBrandId}", command.MedicineBrandId);

            var result = new ServiceOperationResult();

            if (command.MedicineBrandId <= 0)
            {
                logger.LogWarning("DeleteMedicineBrand validation failed: invalid MedicineBrandId {MedicineBrandId}", command.MedicineBrandId);
                result.AddError(Error.Validation("MedicineBrand.Id", "Medicine brand id must be greater than 0."));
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
                logger.LogWarning("DeleteMedicineBrand failed: medicine brand {MedicineBrandId} not found", command.MedicineBrandId);
                result.AddError(MedicineBrandErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineRepository.AnyAsync(m => m.MedicineBrandId == command.MedicineBrandId, cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteMedicineBrand blocked: medicine brand {MedicineBrandId} has medicines", command.MedicineBrandId);
                result.AddError(MedicineBrandErrors.InUse);
                return result;
            }

            medicineBrandRepository.Remove(medicineBrand);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine brand {MedicineBrandId} ({Name}) deleted", medicineBrand.Id, medicineBrand.Name);

            return result;
        }
    }
}
