using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranchesLookup
{
    public sealed record GetBranchesLookupQuery : IQuery<IReadOnlyList<GetBranchesLookupResponse>>;
}
