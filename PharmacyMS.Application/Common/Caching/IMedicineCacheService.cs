using PharmacyMS.Application.Features.Medicines.Common;

namespace PharmacyMS.Application.Common.Caching
{
    public interface IMedicineCacheService
    {
        Task<IReadOnlyList<MedicineResponse>> GetAllMedicinesAsync(CancellationToken cancellationToken = default);
        Task<MedicineResponse?> GetMedicineByIdAsync(int MedicineId, CancellationToken cancellationToken = default);

        Task SetAsync(MedicineResponse medicine, CancellationToken cancellationToken = default);
        Task SetAllAsync(IReadOnlyList<MedicineResponse> medicines, CancellationToken cancellationToken = default);

        Task RemoveAsync(int medicineId, CancellationToken cancellationToken = default);
        Task RemoveAllAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MedicineLookupCacheDto>> GetLookupAsync(CancellationToken cancellationToken = default);
        Task SetLookupAsync(IReadOnlyList<MedicineLookupCacheDto> medicines, CancellationToken cancellationToken = default);
        Task RemoveLookupAsync(CancellationToken cancellationToken = default);
    }
}