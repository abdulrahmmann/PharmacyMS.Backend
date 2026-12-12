using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Branches.Queries.GetDeletedBranches
{
    public sealed class GetDeletedBranchesQueryHandler(
        ICoreRepository<Branch> branchRepository,
        ILogger<GetDeletedBranchesQueryHandler> logger
        ) : IQueryHandler<GetDeletedBranchesQuery, IReadOnlyList<GetDeletedBranchesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetDeletedBranchesResponse>>> Handle(GetDeletedBranchesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetDeletedBranchesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetDeletedBranchesResponse>>();

            var branches = await branchRepository.GetListAsync(
                selector: DeletedBranchSelector,
                options: new QueryOptions<Branch>
                {
                    IncludeSoftDeletion = true,
                    Predicate = b => b.SoftDeletedOn != null,
                    OrderBy = q => q.OrderByDescending(b => b.SoftDeletedOn).ThenBy(b => b.Id)
                },
                cancellationToken: cancellationToken);

            if (branches.Count == 0)
            {
                logger.LogInformation("GetDeletedBranches returned no branches");
                result.AddError(BranchErrors.NoBranchesFound);
                return result;
            }

            logger.LogInformation("GetDeletedBranches returned {Count} branches", branches.Count);

            result.Result = branches;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Branch, GetDeletedBranchesResponse>> DeletedBranchSelector =
            branch => new GetDeletedBranchesResponse(
                branch.Id,
                branch.Code,
                branch.Name,
                branch.LicenseNumber,
                branch.Status,
                branch.Address.City,
                branch.ContactInfo.Phone,
                branch.SoftDeletedOn,
                branch.SoftDeletedBy);
        #endregion
    }
}