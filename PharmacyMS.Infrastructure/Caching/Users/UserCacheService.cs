using MessagePack;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Users;
using System.Linq.Expressions;

namespace PharmacyMS.Infrastructure.Caching.Users
{
    public class UserCacheService(
        ICoreRepository<User> userRepository,
        ILogger<UserCacheService> logger,
        IDistributedCache distributedCache
        ) : IUserCacheService
    {
        private static readonly DistributedCacheEntryOptions options = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        };

        public async Task<IReadOnlyList<UserResponse>> GetAllUsersAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start loading users from cache");

                var cacheData = await distributedCache.GetAsync(UserCacheKeys.AllUsersKey, cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Users loaded successfully from cache");
                    return MessagePackSerializer.Deserialize<List<UserResponse>>(cacheData);
                }

                logger.LogInformation("Users not found in cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read users from cache");
            }

            var users = await userRepository.GetListAsync(
                options: new QueryOptions<User> { AsTracking = false },
                selector: UserSelector,
                cancellationToken: cancellationToken
            );

            logger.LogInformation("Users loaded from database");

            if (users.Count <= 0)
            {
                logger.LogInformation("Users are empty");
                return [];
            }

            await SetAllAsync(users, cancellationToken);

            return users;
        }

        public async Task<UserResponse?> GetUsersByIdAsync(int UserId, CancellationToken cancellationToken = default)
        {
            if (UserId <= 0)
            {
                logger.LogWarning("Invalid user id: {UserId}", UserId);
                return null;
            }

            try
            {
                logger.LogInformation("Start loading user by id: {UserId} from cache", UserId);

                var cacheData = await distributedCache.GetAsync(UserCacheKeys.UserByIdKey(UserId), cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("User by id: {UserId} loaded from cache", UserId);
                    return MessagePackSerializer.Deserialize<UserResponse>(cacheData);
                }

                logger.LogInformation("User by id: {UserId} not found in cache", UserId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read user by id: {UserId} from cache", UserId);
            }

            var user = await userRepository.GetSingleAsync(
                options: new QueryOptions<User>
                {
                    AsTracking = false,
                    Predicate = u => u.Id == UserId
                },
                selector: UserSelector,
                cancellationToken: cancellationToken
            );

            logger.LogInformation("User by id: {UserId} loaded from database", UserId);

            if (user is null)
            {
                logger.LogInformation("User by id: {UserId} not found in database", UserId);
                return null;
            }

            await SetAsync(user, cancellationToken);

            return user;
        }

        public async Task<IReadOnlyList<UserResponse>> GetUsersByBranchAsync(int branchId, CancellationToken cancellationToken = default)
        {
            if (branchId <= 0)
            {
                logger.LogWarning("Invalid branchId: {BranchId}", branchId);
                return [];
            }

            try
            {
                logger.LogInformation("Start loading users by branchId: {BranchId} from cache", branchId);

                var cacheData = await distributedCache.GetAsync(UserCacheKeys.UsersByBranchIdKey(branchId), cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Users by branchId: {BranchId} loaded from cache", branchId);
                    return MessagePackSerializer.Deserialize<List<UserResponse>>(cacheData);
                }

                logger.LogInformation("Users by branchId: {BranchId} not found in cache", branchId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read users by branchId: {BranchId} from cache", branchId);
            }

            var users = await userRepository.GetListAsync(
                options: new QueryOptions<User>
                {
                    AsTracking = false,
                    Predicate = u => u.BranchId == branchId
                },
                selector: UserSelector,
                cancellationToken: cancellationToken
            );

            logger.LogInformation("Users by branchId: {BranchId} loaded from database", branchId);

            if (users.Count <= 0)
            {
                logger.LogInformation("users are empty");
                return [];
            }

            await SetByBranchAsync(branchId, users, cancellationToken);

            logger.LogInformation("users by branch id: {BranchId} are saved successfully to cache", branchId);

            return users;
        }

        public async Task SetAllAsync(IReadOnlyList<UserResponse> users, CancellationToken cancellationToken = default)
        {
            try
            {
                if (users.Count == 0)
                {
                    logger.LogWarning("Users list is empty, nothing to cache");
                    return;
                }

                await distributedCache.SetAsync(
                    key: UserCacheKeys.AllUsersKey,
                    value: MessagePackSerializer.Serialize(users),
                    options: options,
                    token: cancellationToken);

                logger.LogInformation("Users saved to cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save users to cache");
            }
        }

        public async Task SetAsync(UserResponse user, CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.SetAsync(
                    key: UserCacheKeys.UserByIdKey(user.Id),
                    value: MessagePackSerializer.Serialize(user),
                    options: options,
                    token: cancellationToken);

                logger.LogInformation("User by id: {UserId} saved to cache", user.Id);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save user by id: {UserId} to cache", user.Id);
            }
        }

        public async Task SetByBranchAsync(int branchId, IReadOnlyList<UserResponse> users, CancellationToken cancellationToken = default)
        {
            try
            {
                if (users.Count == 0)
                {
                    logger.LogWarning("No users for branchId: {BranchId}, nothing to cache", branchId);
                    return;
                }

                await distributedCache.SetAsync(
                    key: UserCacheKeys.UsersByBranchIdKey(branchId),
                    value: MessagePackSerializer.Serialize(users),
                    options: options,
                    token: cancellationToken);

                logger.LogInformation("Users by branchId: {BranchId} saved to cache", branchId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save users by branchId: {BranchId} to cache", branchId);
            }
        }

        public async Task RemoveAsync(int userId, CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(UserCacheKeys.UserByIdKey(userId), cancellationToken);
                logger.LogInformation("User by id: {UserId} removed from cache", userId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove user by id: {UserId} from cache", userId);
            }
        }

        public async Task RemoveAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(UserCacheKeys.AllUsersKey, cancellationToken);
                logger.LogInformation("All users removed from cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove all users from cache");
            }
        }

        public async Task RemoveByBranchAsync(int branchId, CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(UserCacheKeys.UsersByBranchIdKey(branchId), cancellationToken);
                logger.LogInformation("Users by branchId: {BranchId} removed from cache", branchId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove users by branchId: {BranchId} from cache", branchId);
            }
        }

        #region Private Methods
        private static readonly Expression<Func<User, UserResponse>> UserSelector =
            user => new UserResponse(
                user.Id,
                user.FullName,
                user.UserName,
                user.Email,
                user.PhoneNumber,
                user.Gender,
                user.DateOfBirth,
                user.HireDate,
                user.ProfileImageUrl,
                user.UserTypeId,
                user.UserType.Name,
                user.BranchId,
                user.Branch.Name,
                user.ActivationOn != null);
        #endregion
    }
}
