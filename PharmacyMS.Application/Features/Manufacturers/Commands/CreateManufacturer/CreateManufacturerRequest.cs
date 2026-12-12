using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Features.Manufacturers.Commands.CreateManufacturer
{
    public sealed record CreateManufacturerRequest(
        string Name,
        string? Description,
        Address? Address,
        ContactInfo ContactInfo
    );
}
