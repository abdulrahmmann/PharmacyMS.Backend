using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineTypes.Queries.GetDeletedMedicineTypes
{
    public sealed class GetDeletedMedicineTypesQueryHandler(
        ICoreRepository<MedicineType> medicineTypeRepository,
        ILogger<GetDeletedMedicineTypesQueryHandler> logger
        ) : IQueryHandler<GetDeletedMedicineTypesQuery, IReadOnlyList<GetDeletedMedicineTypesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedMedicineTypesResponse>>> Handle(GetDeletedMedicineTypesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedMedicineTypesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedMedicineTypesResponse>>();

            var medicineTypes = await medicineTypeRepository.GetListAsync(
                selector: DeletedMedicineTypeSelector,
                options: new QueryOptions<MedicineType>
                {
                    IncludeSoftDeletion = true,
                    Predicate = t => t.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(t => t.SoftDeletedOn).ThenBy(t => t.Id)
                },
                cancellationToken: cancellationToken);

            if (medicineTypes.Count == 0)
            {
                logger.LogInformation("GetDeletedMedicineTypes returned no medicine types");
                result.AddError(MedicineTypeErrors.NoMedicineTypesFound);
                return result;
            }

            logger.LogInformation("GetDeletedMedicineTypes returned {Count} medicine types", medicineTypes.Count);

            result.Result = medicineTypes;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineType, GetDeletedMedicineTypesResponse>> DeletedMedicineTypeSelector =
            medicineType => new GetDeletedMedicineTypesResponse(
                medicineType.Id,
                medicineType.Name,
                medicineType.Description,
                medicineType.ImageUrl,
                medicineType.SoftDeletedOn,
                medicineType.SoftDeletedBy);
        #endregion
    }
}
