using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Branches.Errors;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Branches.Commands.UnassignBranchManager
{
    public sealed class UnassignBranchManagerCommandHandler(
        ICoreRepository<Branch> branchRepository,
        IBranchCacheService branchCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UnassignBranchManagerRequest> validator,
        ILogger<UnassignBranchManagerCommandHandler> logger
        ) : ICommandHandler<UnassignBranchManagerCommand, BranchRowVersionResponse>
    {
        public async Task<ServiceOperationResult<BranchRowVersionResponse>> Handle(UnassignBranchManagerCommand command, CancellationToken cancellationToken)
        {
            var request = command.UnassignBranchManagerRequest;

            logger.LogDebug("UnassignBranchManagerCommandHandler is called with BranchId: {BranchId}", command.BranchId);

            var result = new ServiceOperationResult<BranchRowVersionResponse>();

            if (command.BranchId <= 0)
            {
                logger.LogWarning("UnassignBranchManager validation failed: invalid BranchId {BranchId}", command.BranchId);
                result.AddError(Error.Validation("Branch.Id", "Branch id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UnassignBranchManager validation failed for BranchId {BranchId}: {Errors}", command.BranchId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Branch.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var branch = await branchRepository.GetSingleAsync(
                new QueryOptions<Branch> { AsTracking = true, Predicate = b => b.Id == command.BranchId },
                cancellationToken);

            if (branch is null)
            {
                logger.LogWarning("UnassignBranchManager failed: branch {BranchId} not found", command.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            if (branch.RowVersion is null || !branch.RowVersion.SequenceEqual(request.RowVersion))
            {
                logger.LogWarning("UnassignBranchManager failed: branch {BranchId} row version mismatch", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            if (!branch.ManagerUserId.HasValue)
            {
                logger.LogWarning("UnassignBranchManager failed: branch {BranchId} has no manager", command.BranchId);
                result.AddError(BranchErrors.NoManager);
                return result;
            }

            var previousManagerUserId = branch.ManagerUserId;

            branch.ManagerUserId = null;

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                logger.LogWarning("UnassignBranchManager failed: branch {BranchId} was modified concurrently", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            await branchCacheService.RemoveAsync(branch.Id, cancellationToken);

            logger.LogInformation("Manager {ManagerUserId} unassigned from branch {BranchId}", previousManagerUserId, branch.Id);

            result.Result = new BranchRowVersionResponse(branch.Id, branch.RowVersion);

            return result;
        }
    }
}
