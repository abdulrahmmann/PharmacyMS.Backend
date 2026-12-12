using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.CreateManufacturer
{
    public sealed class CreateManufacturerCommandHandler(
        ICoreRepository<Manufacturer> manufacturerRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateManufacturerRequest> validator,
        ILogger<CreateManufacturerCommandHandler> logger
        ) : ICommandHandler<CreateManufacturerCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateManufacturerCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateManufacturerRequest;

            logger.LogDebug("CreateManufacturerCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateManufacturer validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Manufacturer.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await manufacturerRepository.AnyAsync(
                predicate: m => m.Name == name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("CreateManufacturer failed: name {Name} already exists", name);
                result.AddError(ManufacturerErrors.NameDuplicate);
                return result;
            }

            var manufacturer = new Manufacturer
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                Address = MapAddress(request.Address),
                ContactInfo = new ContactInfo(
                    request.ContactInfo.Phone.Trim(),
                    request.ContactInfo.Email.Trim())
            };

            await manufacturerRepository.AddAsync(manufacturer, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Manufacturer {ManufacturerId} ({Name}) created", manufacturer.Id, manufacturer.Name);

            result.Result = manufacturer.Id;
            return result;
        }

        #region Private Methods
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
