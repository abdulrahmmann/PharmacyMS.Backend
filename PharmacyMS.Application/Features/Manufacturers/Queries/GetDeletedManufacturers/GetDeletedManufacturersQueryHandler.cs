using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Manufacturers.Queries.GetDeletedManufacturers
{
    public sealed class GetDeletedManufacturersQueryHandler(
        ICoreRepository<Manufacturer> manufacturerRepository,
        ILogger<GetDeletedManufacturersQueryHandler> logger
        ) : IQueryHandler<GetDeletedManufacturersQuery, IReadOnlyList<GetDeletedManufacturersResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedManufacturersResponse>>> Handle(GetDeletedManufacturersQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedManufacturersQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedManufacturersResponse>>();

            var manufacturers = await manufacturerRepository.GetListAsync(
                selector: DeletedManufacturerSelector,
                options: new QueryOptions<Manufacturer>
                {
                    IncludeSoftDeletion = true,
                    Predicate = m => m.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(m => m.SoftDeletedOn).ThenBy(m => m.Id)
                },
                cancellationToken: cancellationToken);

            if (manufacturers.Count == 0)
            {
                logger.LogInformation("GetDeletedManufacturers returned no manufacturers");
                result.AddError(ManufacturerErrors.NoManufacturersFound);
                return result;
            }

            logger.LogInformation("GetDeletedManufacturers returned {Count} manufacturers", manufacturers.Count);

            result.Result = manufacturers;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Manufacturer, GetDeletedManufacturersResponse>> DeletedManufacturerSelector =
            manufacturer => new GetDeletedManufacturersResponse(
                manufacturer.Id,
                manufacturer.Name,
                manufacturer.Description,
                manufacturer.Address == null ? null : manufacturer.Address.Country,
                manufacturer.ContactInfo.Phone,
                manufacturer.ContactInfo.Email,
                manufacturer.SoftDeletedOn,
                manufacturer.SoftDeletedBy);
        #endregion
    }
}
