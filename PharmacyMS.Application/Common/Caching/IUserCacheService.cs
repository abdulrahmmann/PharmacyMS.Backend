using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Common.Caching
{
    public interface IUserCacheService
    {
        Task<IReadOnlyList<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken = default);
        Task<UserResponse?> GetUsersByIdAsync(int UserId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<UserResponse>> GetUsersByBranchAsync(int branchId, CancellationToken cancellationToken = default);

        Task SetAsync(UserResponse user, CancellationToken cancellationToken = default);
        Task SetAllAsync(IReadOnlyList<UserResponse> users, CancellationToken cancellationToken = default);
        Task SetByBranchAsync(int branchId, IReadOnlyList<UserResponse> users, CancellationToken cancellationToken = default);

        Task RemoveAsync(int userId, CancellationToken cancellationToken = default);
        Task RemoveAllAsync(CancellationToken cancellationToken = default);
        Task RemoveByBranchAsync(int branchId, CancellationToken cancellationToken = default);
    }
}