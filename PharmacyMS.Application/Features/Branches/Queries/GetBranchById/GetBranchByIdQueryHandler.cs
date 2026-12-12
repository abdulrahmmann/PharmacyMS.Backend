using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Application.Features.Branches.Queries.Common;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranchById
{
    public sealed class GetBranchByIdQueryHandler(
        IBranchCacheService branchCacheService,
        ILogger<GetBranchByIdQueryHandler> logger
        ) : IQueryHandler<GetBranchByIdQuery, GetBranchByIdResponse>
    {
        public async Task<ServiceOperationResult<GetBranchByIdResponse>> Handle(GetBranchByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetBranchByIdQueryHandler is called with BranchId: {BranchId}", query.BranchId);

            var result = new ServiceOperationResult<GetBranchByIdResponse>();

            if (query.BranchId <= 0)
            {
                logger.LogWarning("GetBranchById validation failed: invalid BranchId {BranchId}", query.BranchId);
                result.AddError(Error.Validation("Branch.Id", "Branch id must be greater than 0."));
                return result;
            }

            var branch = await branchCacheService.GetByIdAsync(query.BranchId, cancellationToken);

            if (branch is null)
            {
                logger.LogWarning("GetBranchById failed: branch {BranchId} not found", query.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            logger.LogInformation("GetBranchById returned branch {BranchId}", branch.Id);

            result.Result = BranchMapping(branch);

            return result;
        }

        #region Private Methods
        private static GetBranchByIdResponse BranchMapping(BranchResponse branch) =>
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
                branch.Latitude,
                branch.Longitude,
                branch.Phone,
                branch.Email,
                branch.ManagerUserId,
                branch.ManagerName,
                branch.WorkingHours
                    .Select(w => new BranchWorkingHourDto(w.DayOfWeek, w.IsClosed, w.Open24Hours, w.OpeningTime, w.ClosingTime))
                    .ToList(),
                branch.RowVersion);
        #endregion
    }
}
