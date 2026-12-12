using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.DeleteManufacturer
{
    public sealed record DeleteManufacturerCommand(int ManufacturerId) : ICommand;
}
