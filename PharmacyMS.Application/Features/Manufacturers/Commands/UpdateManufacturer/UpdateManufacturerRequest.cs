using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.UpdateManufacturer
{
    public sealed record UpdateManufacturerRequest(
        string Name,
        string? Description,
        Address? Address,
        ContactInfo ContactInfo
    );
}
