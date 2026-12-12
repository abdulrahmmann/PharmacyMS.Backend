using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.RestoreManufacturer
{
    public sealed class RestoreManufacturerCommandHandler(
        ICoreRepository<Manufacturer> manufacturerRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreManufacturerCommandHandler> logger
        ) : ICommandHandler<RestoreManufacturerCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreManufacturerCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreManufacturerCommandHandler is called with ManufacturerId: {ManufacturerId}", command.ManufacturerId);

            var result = new ServiceOperationResult();

            if (command.ManufacturerId <= 0)
            {
                logger.LogWarning("RestoreManufacturer validation failed: invalid ManufacturerId {ManufacturerId}", command.ManufacturerId);
                result.AddError(Error.Validation("Manufacturer.Id", "Manufacturer id must be greater than 0."));
                return result;
            }

            var manufacturer = await manufacturerRepository.GetSingleAsync(
                options: new QueryOptions<Manufacturer>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = m => m.Id == command.ManufacturerId && m.SoftDeletedOn != null
                },
                cancellationToken: cancellationToken);

            if (manufacturer is null)
            {
                logger.LogWarning("RestoreManufacturer failed: deleted manufacturer {ManufacturerId} not found", command.ManufacturerId);
                result.AddError(ManufacturerErrors.NotFound);
                return result;
            }

            var nameExists = await manufacturerRepository.AnyAsync(
                predicate: m => m.Name == manufacturer.Name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("RestoreManufacturer failed: name {Name} is now used by another manufacturer", manufacturer.Name);
                result.AddError(ManufacturerErrors.NameDuplicate);
                return result;
            }

            manufacturer.SoftDeletedOn = null;
            manufacturer.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Manufacturer {ManufacturerId} ({Name}) restored", manufacturer.Id, manufacturer.Name);

            return result;
        }
    }
}
