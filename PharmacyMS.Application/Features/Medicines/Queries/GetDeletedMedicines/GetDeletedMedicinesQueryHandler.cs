using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetDeletedMedicines
{
    public sealed class GetDeletedMedicinesQueryHandler(
        ICoreRepository<Medicine> medicineRepository,
        IValidator<GetDeletedMedicinesRequest> validator,
        ILogger<GetDeletedMedicinesQueryHandler> logger
        ) : IQueryHandler<GetDeletedMedicinesQuery, PagedResult<GetDeletedMedicinesResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetDeletedMedicinesResponse>>> Handle(GetDeletedMedicinesQuery query, CancellationToken cancellationToken)
        {
            var request = query.GetDeletedMedicinesRequest;

            logger.LogDebug("GetDeletedMedicinesQueryHandler is called with {@Request}", request);

            var result = new ServiceOperationResult<PagedResult<GetDeletedMedicinesResponse>>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetDeletedMedicines validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Medicine.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var medicines = await medicineRepository.GetPagedAsync(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                selector: DeletedMedicineSelector,
                options: new QueryOptions<Medicine>
                {
                    IncludeSoftDeletion = true,
                    Predicate = BuildPredicate(request),
                    OrderBy = q => q.OrderByDescending(m => m.SoftDeletedOn).ThenBy(m => m.Id)
                },
                cancellationToken: cancellationToken);

            if (medicines.Data.Count == 0)
            {
                logger.LogInformation("GetDeletedMedicines returned no medicines for {@Request}", request);
                result.AddError(MedicineErrors.NoMedicinesFound);
                return result;
            }

            logger.LogInformation("GetDeletedMedicines returned {Count} of {TotalCount} medicines (page {PageNumber})",
                medicines.Data.Count, medicines.TotalCount, medicines.PageNumber);

            result.Result = medicines;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Medicine, GetDeletedMedicinesResponse>> DeletedMedicineSelector =
            medicine => new GetDeletedMedicinesResponse
            {
                Id = medicine.Id,
                Name = medicine.Name,
                ScientificName = medicine.ScientificName,
                Sku = medicine.Sku,
                ImageUrl = medicine.ImageUrl,
                MedicineCategoryName = medicine.MedicineCategory.Name,
                MedicineBrandName = medicine.MedicineBrand.Name,
                ManufacturerName = medicine.Manufacturer.Name,
                DeletedOn = medicine.SoftDeletedOn,
                DeletedBy = medicine.SoftDeletedBy
            };

        private static Expression<Func<Medicine, bool>> BuildPredicate(GetDeletedMedicinesRequest request)
        {
            var searchKeyword = request.SearchKeyword?.Trim();
            var hasSearchKeyword = !string.IsNullOrWhiteSpace(searchKeyword);

            return medicine =>
                medicine.SoftDeletedOn != null &&
                (!hasSearchKeyword ||
                    medicine.Name.Contains(searchKeyword!) ||
                    medicine.ScientificName.Contains(searchKeyword!) ||
                    medicine.Sku.Contains(searchKeyword!) ||
                    medicine.MedicineCategory.Name.Contains(searchKeyword!) ||
                    medicine.Manufacturer.Name.Contains(searchKeyword!));
        }
        #endregion
    }
}