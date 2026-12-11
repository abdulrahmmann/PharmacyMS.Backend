using PharmacyMS.Application.Common.Models;

namespace PharmacyMS.Application.Features.Users.Queries.GetDeletedUsers
{
    public sealed record GetDeletedUsersRequest : PagedRequest
    {
        public int? BranchId { get; init; }
    }
}
