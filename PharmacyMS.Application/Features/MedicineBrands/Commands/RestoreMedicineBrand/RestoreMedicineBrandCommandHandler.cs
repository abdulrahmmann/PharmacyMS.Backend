using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.RestoreMedicineBrand
{
    public sealed class RestoreMedicineBrandCommandHandler(
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreMedicineBrandCommandHandler> logger
        ) : ICommandHandler<RestoreMedicineBrandCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreMedicineBrandCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreMedicineBrandCommandHandler is called with MedicineBrandId: {MedicineBrandId}", command.MedicineBrandId);

            var result = new ServiceOperationResult();

            if (command.MedicineBrandId <= 0)
            {
                logger.LogWarning("RestoreMedicineBrand validation failed: invalid MedicineBrandId {MedicineBrandId}", command.MedicineBrandId);
                result.AddError(Error.Validation("MedicineBrand.Id", "Medicine brand id must be greater than 0."));
                return result;
            }

            var medicineBrand = await medicineBrandRepository.GetSingleAsync(
                options: new QueryOptions<MedicineBrand>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = t => t.Id == command.MedicineBrandId && t.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (medicineBrand is null)
            {
                logger.LogWarning("RestoreMedicineBrand failed: deleted medicine brand {MedicineBrandId} not found", command.MedicineBrandId);
                result.AddError(MedicineBrandErrors.NotFound);
                return result;
            }

            var nameExists = await medicineBrandRepository.AnyAsync(
                predicate: t => t.Name == medicineBrand.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreMedicineBrand failed: name {Name} is now used by another medicine brand", medicineBrand.Name);
                result.AddError(MedicineBrandErrors.NameDuplicate);
                return result;
            }

            medicineBrand.SoftDeletedOn = null;
            medicineBrand.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine brand {MedicineBrandId} ({Name}) restored", medicineBrand.Id, medicineBrand.Name);

            return result;
        }
    }
}
