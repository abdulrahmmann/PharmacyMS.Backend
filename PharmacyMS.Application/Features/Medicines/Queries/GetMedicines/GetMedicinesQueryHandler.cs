using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicines
{
    public sealed class GetMedicinesQueryHandler(
        ICoreRepository<Medicine> medicineRepository,
        IValidator<GetMedicinesRequest> validator,
        ILogger<GetMedicinesQueryHandler> logger
        ) : IQueryHandler<GetMedicinesQuery, PagedResult<GetMedicinesResponse>>
    {
        public async Task<ServiceOperationResult<PagedResult<GetMedicinesResponse>>> Handle(GetMedicinesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetMedicinesQueryHandler is called with params: {@Request}", query);

            var result = new ServiceOperationResult<PagedResult<GetMedicinesResponse>>();

            var request = query.MedicinesRequest;

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("GetMedicines validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Medicine.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var medicines = await medicineRepository.GetPagedAsync(
                pageNumber: request.PageNumber,
                pageSize: request.PageSize,
                selector: BuildSelector,
                options: new QueryOptions<Medicine>
                {
                    AsTracking = false,
                    OrderBy = m => m.OrderBy(m => m.Name).ThenBy(m => m.ScientificName),
                    Predicate = BuildPredicate(request)
                },
                cancellationToken: cancellationToken
            );

            if (medicines.Data.Count == 0)
            {
                logger.LogInformation("GetMedicines returned no medicines for {@Request}", request);
                result.AddError(MedicineErrors.NoMedicinesFound);
                return result;
            }

            logger.LogInformation("GetMedicines returned {Count} of {TotalCount} medicines (page {PageNumber})",
                medicines.Data.Count, medicines.TotalCount, medicines.PageNumber);

            result.Result = medicines;

            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Medicine, GetMedicinesResponse>> BuildSelector =
            medicine => new GetMedicinesResponse(
                medicine.Id,
                medicine.Name,
                medicine.Description,
                medicine.ScientificName,
                medicine.Sku,
                medicine.ImageUrl,
                medicine.RequiresPrescription,
                medicine.ActivationOn != null,
                medicine.MedicineCategoryId,
                medicine.MedicineCategory.Name,
                medicine.MedicineTypeId,
                medicine.MedicineType.Name,
                medicine.MedicineBrandId,
                medicine.MedicineBrand.Name,
                medicine.DosageFormId,
                medicine.DosageForm.Name,
                medicine.ManufacturerId,
                medicine.Manufacturer.Name,
                medicine.BaseUnit.Name,
                medicine.MedicinePackagings.Where(p => p.IsDefaultSaleUnit).Select(p => p.SellingPrice).FirstOrDefault(),
                medicine.MedicinePackagings.Where(p => p.IsDefaultSaleUnit).Select(p => p.MedicineUnit.Name).FirstOrDefault()
            );

        private static Expression<Func<Medicine, bool>> BuildPredicate(GetMedicinesRequest request)
        {
            var searchKeyword = request.SearchKeyword?.Trim();
            var hasSearchKeyword = !string.IsNullOrWhiteSpace(searchKeyword);

            return medicine =>
                (request.IsActive == null || (request.IsActive == true ? medicine.ActivationOn != null : medicine.ActivationOn == null))
                &&
                (!hasSearchKeyword ||
                    medicine.Name.Contains(searchKeyword!) ||
                    medicine.ScientificName.Contains(searchKeyword!) ||
                    medicine.Sku.Contains(searchKeyword!) ||
                    medicine.MedicineBrand.Name.Contains(searchKeyword!) ||
                    medicine.MedicineType.Name.Contains(searchKeyword!) ||
                    medicine.MedicineCategory.Name.Contains(searchKeyword!) ||
                    medicine.DosageForm.Name.Contains(searchKeyword!));
        }
        #endregion
    }
}
