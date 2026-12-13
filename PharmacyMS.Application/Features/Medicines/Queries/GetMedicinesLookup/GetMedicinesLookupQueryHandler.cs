using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Medicines.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicinesLookup
{
    public sealed class GetMedicinesLookupQueryHandler(
        IMedicineCacheService medicineCacheService,
        IValidator<GetMedicinesLookupRequest> validator,
        ILogger<GetMedicinesLookupQueryHandler> logger
        ) : IQueryHandler<GetMedicinesLookupQuery, PagedResult<GetMedicinesLookupResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetMedicinesLookupResponse>>> Handle(GetMedicinesLookupQuery query, CancellationToken cancellationToken)
        {
            var request = query.GetMedicinesLookupRequest;

            logger.LogDebug("GetMedicinesLookupQueryHandler is called with {@Request}", request);

            var result = new ServiceOperationResult<PagedResult<GetMedicinesLookupResponse>>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetMedicinesLookup validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Medicine.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var medicines = await medicineCacheService.GetLookupAsync(cancellationToken);

            var searchKeyword = request.SearchKeyword?.Trim();
            var hasSearchKeyword = !string.IsNullOrWhiteSpace(searchKeyword);

            var filtered = medicines
                .Where(m => m.IsActive)
                .Where(m => !hasSearchKeyword ||
                    m.Name.Contains(searchKeyword!, StringComparison.OrdinalIgnoreCase) ||
                    m.Sku.Contains(searchKeyword!, StringComparison.OrdinalIgnoreCase))
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Id)
                .ToList();

            var pageResult = new PagedResult<GetMedicinesLookupResponse>
            {
                TotalCount = filtered.Count,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Data = filtered
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(MedicineMapping)
                    .ToList()
            };

            if (pageResult.Data.Count == 0)
            {
                logger.LogInformation("GetMedicinesLookup returned no medicines for {@Request}", request);
                result.AddError(MedicineErrors.NoMedicinesFound);
                return result;
            }

            logger.LogInformation("GetMedicinesLookup returned {Count} of {TotalCount} medicines (page {PageNumber})",
                pageResult.Data.Count, pageResult.TotalCount, pageResult.PageNumber);

            result.Result = pageResult;
            return result;
        }

        #region Private Methods
        private static GetMedicinesLookupResponse MedicineMapping(MedicineLookupCacheDto medicine) => new()
        {
            Id = medicine.Id,
            Name = medicine.Name,
            Sku = medicine.Sku
        };
        #endregion
    }
}
