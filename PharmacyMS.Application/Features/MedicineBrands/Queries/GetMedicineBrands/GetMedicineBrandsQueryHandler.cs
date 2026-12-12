using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineBrands.Queries.GetMedicineBrands
{
    public sealed class GetMedicineBrandsQueryHandler(
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ILogger<GetMedicineBrandsQueryHandler> logger
        ) : IQueryHandler<GetMedicineBrandsQuery, IReadOnlyList<GetMedicineBrandsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetMedicineBrandsResponse>>> Handle(GetMedicineBrandsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetMedicineBrandsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetMedicineBrandsResponse>>();

            var medicineBrands = await medicineBrandRepository.GetListAsync(
                selector: MedicineBrandSelector,
                options: new QueryOptions<MedicineBrand>
                {
                    OrderBy = q => q.OrderBy(t => t.Name)
                },
                cancellationToken: cancellationToken);

            if (medicineBrands.Count == 0)
            {
                logger.LogInformation("GetMedicineBrands returned no medicine brands");
                result.AddError(MedicineBrandErrors.NoMedicineBrandsFound);
                return result;
            }

            logger.LogInformation("GetMedicineBrands returned {Count} medicine brands", medicineBrands.Count);

            result.Result = medicineBrands;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineBrand, GetMedicineBrandsResponse>> MedicineBrandSelector =
            medicineBrand => new GetMedicineBrandsResponse(
                medicineBrand.Id,
                medicineBrand.Name,
                medicineBrand.Description,
                medicineBrand.ImageUrl,
                medicineBrand.Medicines.Count());
        #endregion
    }
}
