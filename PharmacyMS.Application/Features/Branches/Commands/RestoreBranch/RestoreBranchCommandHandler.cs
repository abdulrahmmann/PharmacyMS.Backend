using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;

namespace PharmacyMS.Application.Features.Branches.Commands.RestoreBranch
{
    public class RestoreBranchCommandHandler(
        ICoreRepository<Branch> branchRepository,
        ICoreRepository<User> userRepository,
        IBranchCacheService branchCacheService,
        IUnitOfWork unitOfWork,
        ILogger<RestoreBranchCommandHandler> logger
        ) : ICommandHandler<RestoreBranchCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreBranchCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreBranchCommandHandler is called with BranchId: {BranchId}", command.BranchId);

            var result = new ServiceOperationResult();

            if (command.BranchId <= 0)
            {
                logger.LogWarning("RestoreBranch validation failed: invalid BranchId {BranchId}", command.BranchId);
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
                logger.LogWarning("RestoreBranch failed: deleted branch {BranchId} not found", command.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            var errors = await ValidateBusinessRulesAsync(branch, cancellationToken);

            if (errors.Count > 0)
            {
                logger.LogWarning("RestoreBranch failed for BranchId {BranchId}: {ErrorCodes}", branch.Id, string.Join(", ", errors.Select(e => e.Code)));
                result.AddErrors(errors);
                return result;
            }

            branch.ManagerUserId = null;
            branch.SoftDeletedOn = null;
            branch.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await branchCacheService.RemoveLookupAsync(cancellationToken);
            await branchCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("Branch {BranchId} ({Code}) restored", branch.Id, branch.Code);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(Branch branch, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await branchRepository.AnyAsync(b => b.Code == branch.Code, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.CodeDuplicate);

            if (await branchRepository.AnyAsync(b => b.Name == branch.Name, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.NameDuplicate);

            return errors;
        }
        #endregion
    }
}
