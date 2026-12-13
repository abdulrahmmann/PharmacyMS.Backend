using MessagePack;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Medicines.Common;
using PharmacyMS.Domain.Medicines;
using System.Linq.Expressions;

namespace PharmacyMS.Infrastructure.Caching.Medicines
{
    public class MedicineCacheService(
        ICoreRepository<Medicine> medicineRepository,
        ILogger<MedicineCacheService> logger,
        IDistributedCache distributedCache) : IMedicineCacheService
    {
        private static readonly DistributedCacheEntryOptions CacheOptions = new()
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        };

        public async Task<IReadOnlyList<MedicineResponse>> GetAllMedicinesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start loading medicines from cache");

                var cacheData = await distributedCache.GetAsync(MedicineCacheKeys.AllMedicinesKey, cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Medicines loaded from cache");
                    return MessagePackSerializer.Deserialize<List<MedicineResponse>>(cacheData);
                }

                logger.LogInformation("Medicines not found in cache");

            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read medicines from cache");
            }

            logger.LogInformation("Medicines loaded from database");

            var medicines = await medicineRepository.GetListAsync(
                options: new QueryOptions<Medicine>
                {
                    AsTracking = false
                },
                selector: MedicineSelector,
                cancellationToken: cancellationToken
            );

            await SetAllAsync(medicines, cancellationToken);

            logger.LogInformation("Medicines saved to cache");

            return medicines;
        }

        public async Task<MedicineResponse?> GetMedicineByIdAsync(int MedicineId, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start loading medicine by id: {MedicineId} from cache", MedicineId);

                if (MedicineId <= 0)
                {
                    logger.LogWarning("Invalid medicine id: {MedicineId}", MedicineId);
                    return null;
                }

                var cacheData = await distributedCache.GetAsync(MedicineCacheKeys.MedicineByIdKey(MedicineId), cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Medicine by id: {MedicineId} loaded from cache", MedicineId);
                    return MessagePackSerializer.Deserialize<MedicineResponse>(cacheData);
                }

                logger.LogInformation("Medicine by id: {MedicineId} not found in cache", MedicineId);

            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read medicines from cache");
            }

            var medicine = await medicineRepository.GetSingleAsync(
                options: new QueryOptions<Medicine>
                {
                    AsTracking = false,
                    Predicate = m => m.Id == MedicineId
                },
                selector: MedicineSelector,
                cancellationToken: cancellationToken
             );

            logger.LogInformation("Medicine by id: {MedicineId} loaded from database", MedicineId);

            if (medicine is null)
            {
                logger.LogInformation("Medicine by id: {MedicineId} is null", MedicineId);
                return null;
            }

            await SetAsync(medicine, cancellationToken);

            logger.LogInformation("Medicine by id: {MedicineId} saved to cache", MedicineId);

            return medicine;
        }

        public async Task SetAsync(MedicineResponse medicine, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start saving medicine to cache: {MedicineId}", medicine.Id);

                if (medicine is null)
                {
                    logger.LogWarning("Medicine is null, cannot save to cache");
                    return;
                }

                var cachedData = MessagePackSerializer.Serialize<MedicineResponse>(medicine);

                await distributedCache.SetAsync(
                    key: MedicineCacheKeys.MedicineByIdKey(medicine.Id),
                    value: cachedData,
                    options: CacheOptions,
                    token: cancellationToken);

                logger.LogInformation("Medicine saved to cache: {MedicineId}", medicine.Id);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save medicine {MedicineId} to cache", medicine.Id);
            }
        }

        public async Task SetAllAsync(IReadOnlyList<MedicineResponse> medicines, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start saving medicines to cache");

                if (medicines.Count <= 0)
                {
                    logger.LogWarning("Medicines is empty, cannot save to cache");
                    return;
                }

                var cachedData = MessagePackSerializer.Serialize<IReadOnlyList<MedicineResponse>>(medicines);

                await distributedCache.SetAsync(
                    key: MedicineCacheKeys.AllMedicinesKey,
                    value: cachedData,
                    options: CacheOptions,
                    token: cancellationToken);

                logger.LogInformation("Medicines saved to cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save medicines to cache");
            }
        }

        public async Task RemoveAsync(int medicineId, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start removing medicine id: {MedicineId} from cache", medicineId);

                if (medicineId <= 0)
                {
                    logger.LogWarning("Invalid medicine id: {MedicineId}", medicineId);
                    return;
                }

                await distributedCache.RemoveAsync(
                    key: MedicineCacheKeys.MedicineByIdKey(medicineId),
                    token: cancellationToken
                 );

                logger.LogInformation("Medicine by id: {MedicineId} removed from cache", medicineId);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove medicine id: {MedicineId} from cache", medicineId);
            }
        }

        public async Task RemoveAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start removing all medicines from cache");

                await distributedCache.RemoveAsync(
                    key: MedicineCacheKeys.AllMedicinesKey,
                    token: cancellationToken
                 );

                logger.LogInformation("All medicines removed from cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove medicines from cache");
            }
        }

        public async Task<IReadOnlyList<MedicineLookupCacheDto>> GetLookupAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("Start loading medicine lookup from cache");

                var cacheData = await distributedCache.GetAsync(MedicineCacheKeys.LookupKey, cancellationToken);

                if (cacheData is not null)
                {
                    logger.LogInformation("Medicine lookup loaded successfully from cache");
                    return MessagePackSerializer.Deserialize<List<MedicineLookupCacheDto>>(cacheData);
                }

                logger.LogInformation("Medicine lookup not found in cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to read medicine lookup from cache");
            }

            var medicines = await medicineRepository.GetListAsync(
                selector: LookupSelector,
                options: new QueryOptions<Medicine>
                {
                    OrderBy = q => q.OrderBy(m => m.Name)
                },
                cancellationToken: cancellationToken);

            logger.LogInformation("Medicine lookup loaded from database: {Count} medicines", medicines.Count);

            if (medicines.Count == 0)
            {
                logger.LogInformation("Medicine lookup is empty");
                return [];
            }

            await SetLookupAsync(medicines, cancellationToken);

            return medicines;
        }

        public async Task SetLookupAsync(IReadOnlyList<MedicineLookupCacheDto> medicines, CancellationToken cancellationToken = default)
        {
            try
            {
                if (medicines.Count == 0)
                {
                    logger.LogWarning("Medicine lookup is empty, nothing to cache");
                    return;
                }

                await distributedCache.SetAsync(
                    key: MedicineCacheKeys.LookupKey,
                    value: MessagePackSerializer.Serialize(medicines),
                    options: CacheOptions,
                    token: cancellationToken);

                logger.LogInformation("Medicine lookup saved to cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to save medicine lookup to cache");
            }
        }

        public async Task RemoveLookupAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await distributedCache.RemoveAsync(MedicineCacheKeys.LookupKey, cancellationToken);
                logger.LogInformation("Medicine lookup removed from cache");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to remove medicine lookup from cache");
            }
        }

        #region Private Methods
        private static readonly Expression<Func<Medicine, MedicineLookupCacheDto>> LookupSelector =
            medicine => new MedicineLookupCacheDto(
                medicine.Id,
                medicine.Name,
                medicine.Sku,
                medicine.ActivationOn != null);

        private static readonly Expression<Func<Medicine, MedicineResponse>> MedicineSelector =
            medicine => new MedicineResponse(
                medicine.Id,
                medicine.Name,
                medicine.ScientificName,
                medicine.Description,
                medicine.Sku,
                medicine.RequiresPrescription,
                medicine.ImageUrl,
                medicine.MedicineCategoryId,
                medicine.MedicineCategory.Name,
                medicine.MedicineTypeId,
                medicine.MedicineType.Name,
                medicine.MedicineBrandId,
                medicine.MedicineBrand.Name,
                medicine.BaseUnitId,
                medicine.BaseUnit.Name,
                medicine.DosageFormId,
                medicine.DosageForm.Name,
                medicine.ManufacturerId,
                medicine.Manufacturer.Name);
        #endregion
    }
}