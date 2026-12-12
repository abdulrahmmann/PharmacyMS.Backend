using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.UpdateManufacturer
{
    public sealed record UpdateManufacturerCommand(int ManufacturerId, UpdateManufacturerRequest UpdateManufacturerRequest) : ICommand;
}
