using PharmacyMS.Application.Common.Models;

namespace PharmacyMS.Application.Features.Users.Queries.GetLockedUsers
{
    public sealed record GetLockedUsersRequest : PagedRequest
    {
        public int? BranchId { get; init; }
    }
}
