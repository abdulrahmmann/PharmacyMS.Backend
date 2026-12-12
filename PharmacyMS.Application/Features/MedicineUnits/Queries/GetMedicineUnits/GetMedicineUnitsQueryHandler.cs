using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineUnits.Queries.GetMedicineUnits
{
    public sealed class GetMedicineUnitsQueryHandler(
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        ILogger<GetMedicineUnitsQueryHandler> logger
        ) : IQueryHandler<GetMedicineUnitsQuery, IReadOnlyList<GetMedicineUnitsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetMedicineUnitsResponse>>> Handle(GetMedicineUnitsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetMedicineUnitsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetMedicineUnitsResponse>>();

            var medicineUnits = await medicineUnitRepository.GetListAsync(
                selector: MedicineUnitSelector,
                options: new QueryOptions<MedicineUnit>
                {
                    OrderBy = q => q.OrderBy(d => d.Name)
                },
                cancellationToken: cancellationToken);

            if (medicineUnits.Count == 0)
            {
                logger.LogInformation("GetMedicineUnits returned no medicine units");
                result.AddError(MedicineUnitErrors.NoMedicineUnitsFound);
                return result;
            }

            logger.LogInformation("GetMedicineUnits returned {Count} medicine units", medicineUnits.Count);

            result.Result = medicineUnits;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineUnit, GetMedicineUnitsResponse>> MedicineUnitSelector =
            medicineUnit => new GetMedicineUnitsResponse(
                medicineUnit.Id,
                medicineUnit.Name,
                medicineUnit.Description,
                medicineUnit.Medicines.Count(),
                medicineUnit.MedicinePackagings.Count());
        #endregion
    }
}
