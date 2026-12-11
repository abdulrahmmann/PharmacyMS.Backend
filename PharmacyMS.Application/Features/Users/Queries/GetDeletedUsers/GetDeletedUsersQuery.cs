using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Users.Queries.GetDeletedUsers
{
    public sealed record GetDeletedUsersQuery(GetDeletedUsersRequest GetDeletedUsersRequest) : IQuery<PagedResult<GetDeletedUsersResponse>>;
}
