using PharmacyMS.Domain.Branches.Enums;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranchesLookup
{
    public sealed record GetBranchesLookupResponse(
        int Id,
        string Code,
        string Name,
        BranchStatus Status
    );
}
