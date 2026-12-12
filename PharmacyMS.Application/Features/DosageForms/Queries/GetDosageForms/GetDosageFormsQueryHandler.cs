using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.DosageForms.Queries.GetDosageForms
{
    public sealed class GetDosageFormsQueryHandler(
        ICoreRepository<DosageForm> dosageFormRepository,
        ILogger<GetDosageFormsQueryHandler> logger
        ) : IQueryHandler<GetDosageFormsQuery, IReadOnlyList<GetDosageFormsResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDosageFormsResponse>>> Handle(GetDosageFormsQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDosageFormsQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDosageFormsResponse>>();

            var dosageForms = await dosageFormRepository.GetListAsync(
                selector: DosageFormSelector,
                options: new QueryOptions<DosageForm>
                {
                    OrderBy = q => q.OrderBy(d => d.Name)
                },
                cancellationToken: cancellationToken);

            if (dosageForms.Count == 0)
            {
                logger.LogInformation("GetDosageForms returned no dosage forms");
                result.AddError(DosageFormErrors.NoDosageFormsFound);
                return result;
            }

            logger.LogInformation("GetDosageForms returned {Count} dosage forms", dosageForms.Count);

            result.Result = dosageForms;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<DosageForm, GetDosageFormsResponse>> DosageFormSelector =
            dosageForm => new GetDosageFormsResponse(
                dosageForm.Id,
                dosageForm.Name,
                dosageForm.Description,
                dosageForm.Medicines.Count());
        #endregion
    }
}
