using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineCategories.Queries.GetDeletedMedicineCategories
{
    public sealed class GetDeletedMedicineCategoriesQueryHandler(
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ILogger<GetDeletedMedicineCategoriesQueryHandler> logger
        ) : IQueryHandler<GetDeletedMedicineCategoriesQuery, IReadOnlyList<GetDeletedMedicineCategoriesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedMedicineCategoriesResponse>>> Handle(GetDeletedMedicineCategoriesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedMedicineCategoriesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedMedicineCategoriesResponse>>();

            var medicineCategorys = await medicineCategoryRepository.GetListAsync(
                selector: DeletedMedicineCategorySelector,
                options: new QueryOptions<MedicineCategory>
                {
                    IncludeSoftDeletion = true,
                    Predicate = t => t.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(t => t.SoftDeletedOn).ThenBy(t => t.Id)
                },
                cancellationToken: cancellationToken);

            if (medicineCategorys.Count == 0)
            {
                logger.LogInformation("GetDeletedMedicineCategories returned no medicine categories");
                result.AddError(MedicineCategoryErrors.NoMedicineCategoriesFound);
                return result;
            }

            logger.LogInformation("GetDeletedMedicineCategories returned {Count} medicine categories", medicineCategorys.Count);

            result.Result = medicineCategorys;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineCategory, GetDeletedMedicineCategoriesResponse>> DeletedMedicineCategorySelector =
            medicineCategory => new GetDeletedMedicineCategoriesResponse(
                medicineCategory.Id,
                medicineCategory.Name,
                medicineCategory.Description,
                medicineCategory.ImageUrl,
                medicineCategory.SoftDeletedOn,
                medicineCategory.SoftDeletedBy);
        #endregion
    }
}
