using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;

namespace PharmacyMS.Application.Features.Branches.Commands.DeleteBranch
{
    public class DeleteBranchCommandHandler(
        ICoreRepository<Branch> branchRepository,
        ICoreRepository<User> userRepository,
        IBranchCacheService branchCacheService,
        IUnitOfWork unitOfWork,
        ILogger<DeleteBranchCommandHandler> logger
        ) : ICommandHandler<DeleteBranchCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteBranchCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteBranchCommandHandler is called with param BranchId: {BranchId}", command.BranchId);

            var result = new ServiceOperationResult();

            if (command.BranchId <= 0)
            {
                logger.LogWarning("DeleteBranch validation failed: invalid BranchId {BranchId}", command.BranchId);
                result.AddError(Error.Validation("Branch.Id", "Branch id must be greater than 0."));
                return result;
            }

            var branch = await branchRepository.GetSingleAsync(
                options: new QueryOptions<Branch>
                {
                    AsTracking = true,
                    Predicate = b => b.Id == command.BranchId
                },
                cancellationToken: cancellationToken
            );

            if (branch is null)
            {
                logger.LogWarning("DeleteBranch failed: branch {BranchId} not found", command.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            var connectedUsers = await userRepository.AnyAsync(
                predicate: u => u.BranchId == command.BranchId,
                cancellationToken: cancellationToken
            );

            if (connectedUsers)
            {
                logger.LogWarning("DeleteBranch blocked: branch {BranchId} has assigned users", command.BranchId);
                result.AddError(BranchErrors.HasUsers);
                return result;
            }

            branchRepository.Remove(branch);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            await branchCacheService.RemoveAsync(branch.Id, cancellationToken);
            await branchCacheService.RemoveLookupAsync(cancellationToken);
            await branchCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Branch {BranchId} ({Code}) deleted", branch.Id, branch.Code);

            return result;
        }
    }
}
