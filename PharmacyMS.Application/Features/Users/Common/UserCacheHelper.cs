using PharmacyMS.Application.Common.Caching;

namespace PharmacyMS.Application.Features.Users.Common
{
    public static class UserCacheHelper
    {
        public static async Task InvalidateUsersAsync(
            this IUserCacheService userCacheService,
            IEnumerable<int> userIds,
            IEnumerable<int> branchIds,
            CancellationToken cancellationToken)
        {
            foreach (var userId in userIds.Distinct())
                await userCacheService.RemoveAsync(userId, cancellationToken);

            foreach (var branchId in branchIds.Distinct())
                await userCacheService.RemoveByBranchAsync(branchId, cancellationToken);
        }
    }
}