using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.CreateManufacturer
{
    public sealed record CreateManufacturerCommand(CreateManufacturerRequest CreateManufacturerRequest) : ICommand<int>;
}
