using MessagePack;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Branches.Common;
using System.Linq.Expressions;

namespace PharmacyMS.Infrastructure.Caching.Branch
{
    using Branch = Domain.Branches.Branch;

    public class BranchCacheService(
        ICoreRepository<Branch> branchRepository,
        ILogger<BranchCacheService> logger,
        IDistributedCache distributedCache
        ) : IBranchCacheService
    {
        private static readonly DistributedCacheEntryOptions options = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        };

        public async Task<IReadOnlyList<BranchResponse>> GetBranchesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start loading branches from cache");

                var cacheData = await distributedCache.GetAsync(BranchCacheKeys.AllBranchesKey, cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Branches loaded successfully from cache");
                    return MessagePackSerializer.Deserialize<List<BranchResponse>>(cacheData);
                }

                logger.LogInformation("Branches not found in cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read branches from cache");
            }

            var branches = await branchRepository.GetListAsync(
                selector: BranchSelector,
                options: new QueryOptions<Branch> { AsTracking = false, OrderBy = q => q.OrderBy(b => b.Name) },
                cancellationToken: cancellationToken);

            logger.LogInformation("Branches loaded from database: {Count} branches", branches.Count);

            if (branches.Count == 0)
            {
                logger.LogInformation("Branches are empty");
                return [];
            }

            await SetAllAsync(branches, cancellationToken);

            logger.LogInformation("Branches are saved successfully to cache");

            return branches;
        }

        public async Task<IReadOnlyList<BranchLookupResponse>> GetLookupAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start loading branch lookup from cache");

                var cacheData = await distributedCache.GetAsync(BranchCacheKeys.LookupKey, cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Branch lookup loaded successfully from cache");
                    return MessagePackSerializer.Deserialize<List<BranchLookupResponse>>(cacheData);
                }

                logger.LogInformation("Branch lookup not found in cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read branch lookup from cache");
            }

            var branches = await branchRepository.GetListAsync(
                selector: LookupSelector,
                options: new QueryOptions<Branch> { AsTracking = false, OrderBy = q => q.OrderBy(b => b.Name) },
                cancellationToken: cancellationToken);

            logger.LogInformation("Branch lookup loaded from database: {Count} branches", branches.Count);

            if (branches.Count == 0)
            {
                logger.LogInformation("Branch lookup is empty");
                return [];
            }

            await SetLookupAsync(branches, cancellationToken);

            logger.LogInformation("Branch lookup is saved successfully to cache");

            return branches;
        }

        public async Task<BranchResponse?> GetByIdAsync(int branchId, CancellationToken cancellationToken = default)
        {
            if (branchId <= 0)
            {
                logger.LogWarning("Invalid branch id: {BranchId}", branchId);
                return null;
            }

            try
            {
                logger.LogInformation("Start loading branch by id: {BranchId} from cache", branchId);

                var cacheData = await distributedCache.GetAsync(BranchCacheKeys.BranchByIdKey(branchId), cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Branch by id: {BranchId} loaded from cache", branchId);
                    return MessagePackSerializer.Deserialize<BranchResponse>(cacheData);
                }

                logger.LogInformation("Branch by id: {BranchId} not found in cache", branchId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read branch by id: {BranchId} from cache", branchId);
            }

            var branch = await branchRepository.GetSingleAsync(
                selector: BranchSelector,
                options: new QueryOptions<Branch> { AsTracking = false, Predicate = b => b.Id == branchId },
                cancellationToken: cancellationToken);

            logger.LogInformation("Branch by id: {BranchId} loaded from database", branchId);

            if (branch is null)
            {
                logger.LogInformation("Branch by id: {BranchId} not found in database", branchId);
                return null;
            }

            await SetAsync(branch, cancellationToken);

            logger.LogInformation("Branch by id: {BranchId} is saved successfully to cache", branchId);

            return branch;
        }

        public async Task SetLookupAsync(IReadOnlyList<BranchLookupResponse> branches, CancellationToken cancellationToken = default)
        {
            try
            {
                if (branches.Count == 0)
                {
                    logger.LogWarning("Branch lookup is empty, nothing to cache");
                    return;
                }

                await distributedCache.SetAsync(
                    key: BranchCacheKeys.LookupKey,
                    value: MessagePackSerializer.Serialize(branches),
                    options: options,
                    token: cancellationToken);

                logger.LogInformation("Branch lookup saved to cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save branch lookup to cache");
            }
        }

        public async Task SetAsync(BranchResponse branch, CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.SetAsync(
                    key: BranchCacheKeys.BranchByIdKey(branch.Id),
                    value: MessagePackSerializer.Serialize(branch),
                    options: options,
                    token: cancellationToken);

                logger.LogInformation("Branch by id: {BranchId} saved to cache", branch.Id);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save branch by id: {BranchId} to cache", branch.Id);
            }
        }

        public async Task RemoveLookupAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(BranchCacheKeys.LookupKey, cancellationToken);
                logger.LogInformation("Branch lookup removed from cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove branch lookup from cache");
            }
        }

        public async Task RemoveAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(BranchCacheKeys.AllBranchesKey, cancellationToken);
                logger.LogInformation("All branches removed from cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove all branches from cache");
            }
        }

        public async Task RemoveAsync(int branchId, CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(BranchCacheKeys.BranchByIdKey(branchId), cancellationToken);
                logger.LogInformation("Branch by id: {BranchId} removed from cache", branchId);

                await distributedCache.RemoveAsync(BranchCacheKeys.AllBranchesKey, cancellationToken);
                logger.LogInformation("All branches removed from cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove branch by id: {BranchId} and all branches from cache", branchId);
            }
        }

        #region Private Methods
        private async Task SetAllAsync(IReadOnlyList<BranchResponse> branches, CancellationToken cancellationToken)
        {
            try
            {
                if (branches.Count == 0)
                {
                    logger.LogWarning("Branches list is empty, nothing to cache");
                    return;
                }

                await distributedCache.SetAsync(
                    key: BranchCacheKeys.AllBranchesKey,
                    value: MessagePackSerializer.Serialize(branches),
                    options: options,
                    token: cancellationToken);

                logger.LogInformation("Branches saved to cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save branches to cache");
            }
        }

        private static readonly Expression<Func<Branch, BranchLookupResponse>> LookupSelector =
            branch => new BranchLookupResponse(
                branch.Id,
                branch.Code,
                branch.Name,
                branch.Status);

        private static readonly Expression<Func<Branch, BranchResponse>> BranchSelector =
            branch => new BranchResponse(
                branch.Id,
                branch.Code,
                branch.Name,
                branch.Description,
                branch.LicenseNumber,
                branch.Status,
                branch.Address.Country,
                branch.Address.City,
                branch.Address.Street,
                branch.Address.Latitude,
                branch.Address.Longitude,
                branch.ContactInfo.Phone,
                branch.ContactInfo.Email,
                branch.ManagerUserId,
                branch.ManagerUser != null ? branch.ManagerUser.FullName : null,
                branch.WorkingHours
                    .OrderBy(w => w.DayOfWeek)
                    .Select(w => new BranchWorkingHourResponse(w.DayOfWeek, w.IsClosed, w.Open24Hours, w.OpeningTime, w.ClosingTime))
                    .ToList(),
                branch.RowVersion);
        #endregion
    }
}
