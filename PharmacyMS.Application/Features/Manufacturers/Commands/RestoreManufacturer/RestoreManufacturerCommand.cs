using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.RestoreManufacturer
{
    public sealed record RestoreManufacturerCommand(int ManufacturerId) : ICommand;
}
