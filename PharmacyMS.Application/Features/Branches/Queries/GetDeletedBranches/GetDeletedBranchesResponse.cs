using PharmacyMS.Domain.Branches.Enums;

namespace PharmacyMS.Application.Features.Branches.Queries.GetDeletedBranches
{
    public sealed record GetDeletedBranchesResponse(
        int Id,
        string Code,
        string Name,
        string LicenseNumber,
        BranchStatus Status,
        string City,
        string Phone,
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
