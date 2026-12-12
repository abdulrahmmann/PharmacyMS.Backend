using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.DeleteManufacturer
{
    public sealed class DeleteManufacturerCommandHandler(
        ICoreRepository<Manufacturer> manufacturerRepository,
        ICoreRepository<Medicine> medicineRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteManufacturerCommandHandler> logger
        ) : ICommandHandler<DeleteManufacturerCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteManufacturerCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteManufacturerCommandHandler is called with ManufacturerId: {ManufacturerId}", command.ManufacturerId);

            var result = new ServiceOperationResult();

            if (command.ManufacturerId <= 0)
            {
                logger.LogWarning("DeleteManufacturer validation failed: invalid ManufacturerId {ManufacturerId}", command.ManufacturerId);
                result.AddError(Error.Validation("Manufacturer.Id", "Manufacturer id must be greater than 0."));
                return result;
            }

            var manufacturer = await manufacturerRepository.GetSingleAsync(
                options: new QueryOptions<Manufacturer>
                {
                    AsTracking = true,
                    Predicate = m => m.Id == command.ManufacturerId
                },
                cancellationToken: cancellationToken);

            if (manufacturer is null)
            {
                logger.LogWarning("DeleteManufacturer failed: manufacturer {ManufacturerId} not found", command.ManufacturerId);
                result.AddError(ManufacturerErrors.NotFound);
                return result;
            }

            var connectedMedicines = await medicineRepository.AnyAsync(
                predicate: m => m.ManufacturerId == command.ManufacturerId,
                cancellationToken: cancellationToken);

            if (connectedMedicines)
            {
                logger.LogWarning("DeleteManufacturer blocked: manufacturer {ManufacturerId} has medicines", command.ManufacturerId);
                result.AddError(ManufacturerErrors.InUse);
                return result;
            }

            manufacturerRepository.Remove(manufacturer);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Manufacturer {ManufacturerId} ({Name}) deleted", manufacturer.Id, manufacturer.Name);

            return result;
        }
    }
}
