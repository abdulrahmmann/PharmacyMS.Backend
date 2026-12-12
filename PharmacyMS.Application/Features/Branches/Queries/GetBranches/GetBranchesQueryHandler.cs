using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Application.Features.Branches.Queries.Common;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranches
{
    public sealed class GetBranchesQueryHandler(
        IBranchCacheService branchCacheService,
        ILogger<GetBranchesQueryHandler> logger
        ) : IQueryHandler<GetBranchesQuery, IReadOnlyList<GetBranchesResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetBranchesResponse>>> Handle(GetBranchesQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetBranchesQueryHandler is called");

            var result = new ServiceOperationResult<IReadOnlyList<GetBranchesResponse>>();

            var branches = await branchCacheService.GetBranchesAsync(cancellationToken);

            if (branches.Count == 0)
            {
                logger.LogInformation("GetBranches returned no branches");
                result.AddError(BranchErrors.NoBranchesFound);
                return result;
            }

            logger.LogInformation("GetBranches returned {Count} branches", branches.Count);

            result.Result = branches.Select(BranchMapping).ToList();

            return result;
        }

        #region Private Methods
        private static GetBranchesResponse BranchMapping(BranchResponse branch) =>
            new(
                branch.Id,
                branch.Code,
                branch.Name,
                branch.Description,
                branch.LicenseNumber,
                branch.Status,
                branch.Country,
                branch.City,
                branch.Street,
                branch.Phone,
                branch.Email,
                branch.ManagerUserId,
                branch.ManagerName,
                branch.WorkingHours
                    .Select(w => new BranchWorkingHourDto(w.DayOfWeek, w.IsClosed, w.Open24Hours, w.OpeningTime, w.ClosingTime))
                    .ToList());
        #endregion
    }
}
