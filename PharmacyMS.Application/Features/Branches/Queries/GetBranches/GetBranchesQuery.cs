using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranches
{
    public sealed record GetBranchesQuery : IQuery<IReadOnlyList<GetBranchesResponse>>;
}
