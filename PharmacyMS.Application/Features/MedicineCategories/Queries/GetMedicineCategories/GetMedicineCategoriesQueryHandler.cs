using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineCategories.Queries.GetMedicineCategories
{
    public sealed class GetMedicineCategoriesQueryHandler(
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ILogger<GetMedicineCategoriesQueryHandler> logger
        ) : IQueryHandler<GetMedicineCategoriesQuery, IReadOnlyList<GetMedicineCategoriesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetMedicineCategoriesResponse>>> Handle(GetMedicineCategoriesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetMedicineCategoriesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetMedicineCategoriesResponse>>();

            var medicineCategorys = await medicineCategoryRepository.GetListAsync(
                selector: MedicineCategorySelector,
                options: new QueryOptions<MedicineCategory>
                {
                    OrderBy = q => q.OrderBy(t => t.Name)
                },
                cancellationToken: cancellationToken);

            if (medicineCategorys.Count == 0)
            {
                logger.LogInformation("GetMedicineCategories returned no medicine categories");
                result.AddError(MedicineCategoryErrors.NoMedicineCategoriesFound);
                return result;
            }

            logger.LogInformation("GetMedicineCategories returned {Count} medicine categories", medicineCategorys.Count);

            result.Result = medicineCategorys;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineCategory, GetMedicineCategoriesResponse>> MedicineCategorySelector =
            medicineCategory => new GetMedicineCategoriesResponse(
                medicineCategory.Id,
                medicineCategory.Name,
                medicineCategory.Description,
                medicineCategory.ImageUrl,
                medicineCategory.Medicines.Count());
        #endregion
    }
}
