using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineUnits.Queries.GetDeletedMedicineUnits
{
    public sealed class GetDeletedMedicineUnitsQueryHandler(
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        ILogger<GetDeletedMedicineUnitsQueryHandler> logger
        ) : IQueryHandler<GetDeletedMedicineUnitsQuery, IReadOnlyList<GetDeletedMedicineUnitsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedMedicineUnitsResponse>>> Handle(GetDeletedMedicineUnitsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedMedicineUnitsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedMedicineUnitsResponse>>();

            var medicineUnits = await medicineUnitRepository.GetListAsync(
                selector: DeletedMedicineUnitSelector,
                options: new QueryOptions<MedicineUnit>
                {
                    IncludeSoftDeletion = true,
                    Predicate = d => d.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(d => d.SoftDeletedOn).ThenBy(d => d.Id)
                },
                cancellationToken: cancellationToken);

            if (medicineUnits.Count == 0)
            {
                logger.LogInformation("GetDeletedMedicineUnits returned no medicine units");
                result.AddError(MedicineUnitErrors.NoMedicineUnitsFound);
                return result;
            }

            logger.LogInformation("GetDeletedMedicineUnits returned {Count} medicine units", medicineUnits.Count);

            result.Result = medicineUnits;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineUnit, GetDeletedMedicineUnitsResponse>> DeletedMedicineUnitSelector =
            medicineUnit => new GetDeletedMedicineUnitsResponse(
                medicineUnit.Id,
                medicineUnit.Name,
                medicineUnit.Description,
                medicineUnit.SoftDeletedOn,
                medicineUnit.SoftDeletedBy);
        #endregion
    }
}
