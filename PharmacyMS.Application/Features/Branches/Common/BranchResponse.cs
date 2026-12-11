using MessagePack;
using PharmacyMS.Domain.Branches.Enums;

namespace PharmacyMS.Application.Features.Branches.Common
{
    [MessagePackObject]
    public sealed record BranchResponse(
        [property: Key(0)] int Id,
        [property: Key(1)] string Code,
        [property: Key(2)] string Name,
        [property: Key(3)] string? Description,
        [property: Key(4)] string LicenseNumber,
        [property: Key(5)] BranchStatus Status,
        [property: Key(6)] string Country,
        [property: Key(7)] string City,
        [property: Key(8)] string Street,
        [property: Key(9)] decimal? Latitude,
        [property: Key(10)] decimal? Longitude,
        [property: Key(11)] string Phone,
        [property: Key(12)] string Email,
        [property: Key(13)] int? ManagerUserId,
        [property: Key(14)] string? ManagerName,
        [property: Key(15)] IReadOnlyList<BranchWorkingHourResponse> WorkingHours,
        [property: Key(16)] byte[]? RowVersion
    );
}
