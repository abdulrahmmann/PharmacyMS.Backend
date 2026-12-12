using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Manufacturers.Queries.GetManufacturers
{
    public sealed class GetManufacturersQueryHandler(
        ICoreRepository<Manufacturer> manufacturerRepository,
        ILogger<GetManufacturersQueryHandler> logger
        ) : IQueryHandler<GetManufacturersQuery, IReadOnlyList<GetManufacturersResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetManufacturersResponse>>> Handle(GetManufacturersQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetManufacturersQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetManufacturersResponse>>();

            var manufacturers = await manufacturerRepository.GetListAsync(
                selector: ManufacturerSelector,
                options: new QueryOptions<Manufacturer>
                {
                    OrderBy = q => q.OrderBy(m => m.Name)
                },
                cancellationToken: cancellationToken);

            if (manufacturers.Count == 0)
            {
                logger.LogInformation("GetManufacturers returned no manufacturers");
                result.AddError(ManufacturerErrors.NoManufacturersFound);
                return result;
            }

            logger.LogInformation("GetManufacturers returned {Count} manufacturers", manufacturers.Count);

            result.Result = manufacturers;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Manufacturer, GetManufacturersResponse>> ManufacturerSelector =
            manufacturer => new GetManufacturersResponse(
                manufacturer.Id,
                manufacturer.Name,
                manufacturer.Description,
                manufacturer.Address,
                manufacturer.ContactInfo,
                manufacturer.Medicines.Count());
        #endregion
    }
}
