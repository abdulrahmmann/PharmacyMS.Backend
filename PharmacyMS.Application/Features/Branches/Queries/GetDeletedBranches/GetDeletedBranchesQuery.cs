using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Queries.GetDeletedBranches
{
    public sealed record GetDeletedBranchesQuery : IQuery<IReadOnlyList<GetDeletedBranchesResponse>>;
}
