using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranchesLookup
{
    public sealed class GetBranchesLookupQueryHandler(
        IBranchCacheService branchCacheService,
        ILogger<GetBranchesLookupQueryHandler> logger
        ) : IQueryHandler<GetBranchesLookupQuery, IReadOnlyList<GetBranchesLookupResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetBranchesLookupResponse>>> Handle(GetBranchesLookupQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetBranchesLookupQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetBranchesLookupResponse>>();

            var branches = await branchCacheService.GetLookupAsync(cancellationToken);

            if (branches.Count == 0)
            {
                logger.LogInformation("GetBranchesLookup returned no branches");
                result.AddError(BranchErrors.NoBranchesFound);
                return result;
            }

            logger.LogInformation("GetBranchesLookup returned {Count} branches", branches.Count);

            result.Result = branches.Select(BranchMapping).ToList();

            return result;
        }

        #region Private Methods
        private static GetBranchesLookupResponse BranchMapping(BranchLookupResponse branch) =>
            new(
                branch.Id,
                branch.Code,
                branch.Name,
                branch.Status);
        #endregion
    }
}