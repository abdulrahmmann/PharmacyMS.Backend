namespace PharmacyMS.Infrastructure.Caching.Users
{
    public static class UserCacheKeys
    {
        private const string Prefix = "users";
        public const string AllUsersKey = $"{Prefix}:all";
        public static string UserByIdKey(int userId) => $"{Prefix}:id:{userId}";
        public static string UsersByBranchIdKey(int branchId) => $"{Prefix}:branch:{branchId}";
    }
}