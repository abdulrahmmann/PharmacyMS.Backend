using PharmacyMS.Application.Features.Branches.Common;

namespace PharmacyMS.Application.Common.Caching
{
    public interface IBranchCacheService
    {
        Task<IReadOnlyList<BranchResponse>> GetBranchesAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<BranchLookupResponse>> GetLookupAsync(CancellationToken cancellationToken = default);
        Task<BranchResponse?> GetByIdAsync(int branchId, CancellationToken cancellationToken = default);

        Task SetLookupAsync(IReadOnlyList<BranchLookupResponse> branches, CancellationToken cancellationToken = default);
        Task SetAsync(BranchResponse branch, CancellationToken cancellationToken = default);

        Task RemoveLookupAsync(CancellationToken cancellationToken = default);
        Task RemoveAllAsync(CancellationToken cancellationToken = default);
        Task RemoveAsync(int branchId, CancellationToken cancellationToken = default);
    }
}
