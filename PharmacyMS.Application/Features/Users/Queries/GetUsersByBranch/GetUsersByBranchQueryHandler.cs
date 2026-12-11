using MapsterMapper;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Queries.GetUserById;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsersByBranch
{
    public class GetUsersByBranchQueryHandler(
        IUserCacheService userCacheService,
        ICoreRepository<Branch> branchRepository,
        IMapper mapper,
        ILogger<GetUsersByBranchQueryHandler> logger
        ) : IQueryHandler<GetUsersByBranchQuery, IReadOnlyList<GetUserByIdResponse>>
    {
        public async Task<ServiceOperationResult<IReadOnlyList<GetUserByIdResponse>>> Handle(GetUsersByBranchQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetUsersByBranchQueryHandler is called with param: BranchId: {BranchId}", query.BranchId);

            var result = new ServiceOperationResult<IReadOnlyList<GetUserByIdResponse>>();

            if (query.BranchId <= 0)
            {
                logger.LogWarning("GetUsersByBranch validation failed: invalid BranchId {BranchId}", query.BranchId);
                result.AddError(Error.Validation("User.BranchId", "Branch id must be greater than 0."));
                return result;
            }

            var branchExists = await branchRepository.AnyAsync(b => b.Id == query.BranchId, cancellationToken: cancellationToken);

            if (!branchExists)
            {
                logger.LogWarning("Branch {BranchId} not found", query.BranchId);
                result.AddError(UserErrors.BranchNotFound);
                return result;
            }

            var users = await userCacheService.GetUsersByBranchAsync(query.BranchId, cancellationToken);

            if (users.Count == 0)
            {
                logger.LogInformation("no users found for branch: {BranchId}", query.BranchId);
                result.AddError(UserErrors.NoUsersFound);
                return result;
            }

            logger.LogInformation("GetUsersByBranch returned {Count} users for BranchId {BranchId}", users.Count, query.BranchId);

            result.Result = mapper.Map<List<GetUserByIdResponse>>(users);
            return result;
        }
    }
}
