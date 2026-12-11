using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Users.Queries.GetLockedUsers
{
    public sealed record GetLockedUsersQuery(GetLockedUsersRequest GetLockedUsersRequest) : IQuery<PagedResult<GetLockedUsersResponse>>;
}
