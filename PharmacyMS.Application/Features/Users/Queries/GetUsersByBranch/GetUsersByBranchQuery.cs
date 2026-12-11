using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsersByBranch
{
    public sealed record GetUsersByBranchQuery(int BranchId) : IQuery<IReadOnlyList<UserDetailsResponse>>;
}
