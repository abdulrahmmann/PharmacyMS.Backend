using PharmacyMS.Application.Features.Branches.Queries.Common;
using PharmacyMS.Domain.Branches.Enums;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranchById
{
    public sealed record GetBranchByIdResponse(
        int Id,
        string Code,
        string Name,
        string? Description,
        string LicenseNumber,
        BranchStatus Status,
        string Country,
        string City,
        string Street,
        decimal? Latitude,
        decimal? Longitude,
        string Phone,
        string Email,
        int? ManagerUserId,
        string? ManagerName,
        IReadOnlyList<BranchWorkingHourDto> WorkingHours,
        byte[]? RowVersion
    );
}
