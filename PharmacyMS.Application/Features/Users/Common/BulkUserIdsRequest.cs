namespace PharmacyMS.Application.Features.Users.Common
{
    public sealed record BulkUserIdsRequest(IReadOnlyList<int> UserIds);
}
