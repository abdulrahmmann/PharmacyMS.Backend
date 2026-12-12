using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineBrands.Queries.GetDeletedMedicineBrands
{
    public sealed class GetDeletedMedicineBrandsQueryHandler(
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ILogger<GetDeletedMedicineBrandsQueryHandler> logger
        ) : IQueryHandler<GetDeletedMedicineBrandsQuery, IReadOnlyList<GetDeletedMedicineBrandsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedMedicineBrandsResponse>>> Handle(GetDeletedMedicineBrandsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedMedicineBrandsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedMedicineBrandsResponse>>();

            var medicineBrands = await medicineBrandRepository.GetListAsync(
                selector: DeletedMedicineBrandSelector,
                options: new QueryOptions<MedicineBrand>
                {
                    IncludeSoftDeletion = true,
                    Predicate = t => t.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(t => t.SoftDeletedOn).ThenBy(t => t.Id)
                },
                cancellationToken: cancellationToken);

            if (medicineBrands.Count == 0)
            {
                logger.LogInformation("GetDeletedMedicineBrands returned no medicine brands");
                result.AddError(MedicineBrandErrors.NoMedicineBrandsFound);
                return result;
            }

            logger.LogInformation("GetDeletedMedicineBrands returned {Count} medicine brands", medicineBrands.Count);

            result.Result = medicineBrands;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineBrand, GetDeletedMedicineBrandsResponse>> DeletedMedicineBrandSelector =
            medicineBrand => new GetDeletedMedicineBrandsResponse(
                medicineBrand.Id,
                medicineBrand.Name,
                medicineBrand.Description,
                medicineBrand.ImageUrl,
                medicineBrand.SoftDeletedOn,
                medicineBrand.SoftDeletedBy);
        #endregion
    }
}
