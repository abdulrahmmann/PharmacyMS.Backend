using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsers
{
    public sealed record GetUsersQuery(GetUsersRequest GetUsersRequest) : IQuery<PagedResult<GetUsersResponse>>;
}