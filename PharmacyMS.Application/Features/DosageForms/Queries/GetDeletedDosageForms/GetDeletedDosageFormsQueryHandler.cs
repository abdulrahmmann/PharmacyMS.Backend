using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.DosageForms.Queries.GetDeletedDosageForms
{
    public sealed class GetDeletedDosageFormsQueryHandler(
        ICoreRepository<DosageForm> dosageFormRepository,
        ILogger<GetDeletedDosageFormsQueryHandler> logger
        ) : IQueryHandler<GetDeletedDosageFormsQuery, IReadOnlyList<GetDeletedDosageFormsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedDosageFormsResponse>>> Handle(GetDeletedDosageFormsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedDosageFormsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedDosageFormsResponse>>();

            var dosageForms = await dosageFormRepository.GetListAsync(
                selector: DeletedDosageFormSelector,
                options: new QueryOptions<DosageForm>
                {
                    IncludeSoftDeletion = true,
                    Predicate = d => d.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(d => d.SoftDeletedOn).ThenBy(d => d.Id)
                },
                cancellationToken: cancellationToken);

            if (dosageForms.Count == 0)
            {
                logger.LogInformation("GetDeletedDosageForms returned no dosage forms");
                result.AddError(DosageFormErrors.NoDosageFormsFound);
                return result;
            }

            logger.LogInformation("GetDeletedDosageForms returned {Count} dosage forms", dosageForms.Count);

            result.Result = dosageForms;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<DosageForm, GetDeletedDosageFormsResponse>> DeletedDosageFormSelector =
            dosageForm => new GetDeletedDosageFormsResponse(
                dosageForm.Id,
                dosageForm.Name,
                dosageForm.Description,
                dosageForm.SoftDeletedOn,
                dosageForm.SoftDeletedBy);
        #endregion
    }
}
