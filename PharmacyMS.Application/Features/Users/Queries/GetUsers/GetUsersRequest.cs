using PharmacyMS.Application.Common.Models;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsers
{
    public sealed record GetUsersRequest : PagedRequest
    {
        public int? BranchId { get; init; }
    }
}
