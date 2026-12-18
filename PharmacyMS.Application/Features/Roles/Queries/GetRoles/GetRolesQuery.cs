using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Roles.Queries.GetRoles
{
    public sealed record GetRolesQuery(GetRolesRequest GetRolesRequest) : IQuery<PagedResult<GetRolesResponse>>;
}