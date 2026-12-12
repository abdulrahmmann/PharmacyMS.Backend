using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.UpdateManufacturer
{
    public sealed class UpdateManufacturerCommandHandler(
        ICoreRepository<Manufacturer> manufacturerRepository,
        ICoreRepository<Medicine> medicineRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateManufacturerRequest> validator,
        ILogger<UpdateManufacturerCommandHandler> logger
        ) : ICommandHandler<UpdateManufacturerCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateManufacturerCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateManufacturerRequest;

            logger.LogDebug("UpdateManufacturerCommandHandler is called with ManufacturerId: {ManufacturerId}", command.ManufacturerId);

            var result = new ServiceOperationResult();

            if (command.ManufacturerId <= 0)
            {
                logger.LogWarning("UpdateManufacturer validation failed: invalid ManufacturerId {ManufacturerId}", command.ManufacturerId);
                result.AddError(Error.Validation("Manufacturer.Id", "Manufacturer id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateManufacturer validation failed for ManufacturerId {ManufacturerId}: {Errors}", command.ManufacturerId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Manufacturer.{e.PropertyName}", e.ErrorMessage)));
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
                logger.LogWarning("UpdateManufacturer failed: manufacturer {ManufacturerId} not found", command.ManufacturerId);
                result.AddError(ManufacturerErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await manufacturerRepository.AnyAsync(
                predicate: m => m.Name == name && m.Id != command.ManufacturerId,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("UpdateManufacturer failed: name {Name} already exists", name);
                result.AddError(ManufacturerErrors.NameDuplicate);
                return result;
            }

            var nameChanged = !string.Equals(manufacturer.Name, name, StringComparison.Ordinal);

            manufacturer.Name = name;
            manufacturer.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            manufacturer.Address = MapAddress(request.Address);
            manufacturer.ContactInfo = new ContactInfo(
                request.ContactInfo.Phone.Trim(),
                request.ContactInfo.Email.Trim());

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (nameChanged)
                await InvalidateMedicinesOfManufacturerAsync(manufacturer.Id, cancellationToken);

            logger.LogInformation("Manufacturer {ManufacturerId} updated", manufacturer.Id);

            return result;
        }

        #region Private Methods
        private async Task InvalidateMedicinesOfManufacturerAsync(int manufacturerId, CancellationToken cancellationToken)
        {
            var medicineIds = await medicineRepository.GetListAsync(
                selector: m => m.Id,
                options: new QueryOptions<Medicine>
                {
                    Predicate = m => m.ManufacturerId == manufacturerId
                },
                cancellationToken: cancellationToken);

            if (medicineIds.Count == 0)
                return;

            foreach (var medicineId in medicineIds)
                await medicineCacheService.RemoveAsync(medicineId, cancellationToken);

            await medicineCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Cleared {Count} cached medicines after renaming manufacturer {ManufacturerId}", medicineIds.Count, manufacturerId);
        }

        private static Address? MapAddress(Address? address) =>
            address is null
                ? null
                : new Address(
                    address.Country.Trim(),
                    address.City.Trim(),
                    address.Street.Trim(),
                    address.Latitude,
                    address.Longitude);
        #endregion
    }
}
