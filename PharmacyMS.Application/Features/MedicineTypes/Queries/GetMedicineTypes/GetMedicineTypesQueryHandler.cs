using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.MedicineTypes.Queries.GetMedicineTypes
{
    public sealed class GetMedicineTypesQueryHandler(
        ICoreRepository<MedicineType> medicineTypeRepository,
        ILogger<GetMedicineTypesQueryHandler> logger
        ) : IQueryHandler<GetMedicineTypesQuery, IReadOnlyList<GetMedicineTypesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetMedicineTypesResponse>>> Handle(GetMedicineTypesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetMedicineTypesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetMedicineTypesResponse>>();

            var medicineTypes = await medicineTypeRepository.GetListAsync(
                selector: MedicineTypeSelector,
                options: new QueryOptions<MedicineType>
                {
                    OrderBy = q => q.OrderBy(t => t.Name)
                },
                cancellationToken: cancellationToken);

            if (medicineTypes.Count == 0)
            {
                logger.LogInformation("GetMedicineTypes returned no medicine types");
                result.AddError(MedicineTypeErrors.NoMedicineTypesFound);
                return result;
            }

            logger.LogInformation("GetMedicineTypes returned {Count} medicine types", medicineTypes.Count);

            result.Result = medicineTypes;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<MedicineType, GetMedicineTypesResponse>> MedicineTypeSelector =
            medicineType => new GetMedicineTypesResponse(
                medicineType.Id,
                medicineType.Name,
                medicineType.Description,
                medicineType.ImageUrl,
                medicineType.Medicines.Count());
        #endregion
    }
}
