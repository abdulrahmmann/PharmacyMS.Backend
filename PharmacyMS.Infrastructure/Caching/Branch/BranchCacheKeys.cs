namespace PharmacyMS.Infrastructure.Caching.Branch
{
    public static class BranchCacheKeys
    {
        private const string Prefix = "branches";
        public const string AllBranchesKey = $"{Prefix}:all";
        public const string LookupKey = $"{Prefix}:lookup";
        public static string BranchByIdKey(int branchId) => $"{Prefix}:id:{branchId}";
    }
}