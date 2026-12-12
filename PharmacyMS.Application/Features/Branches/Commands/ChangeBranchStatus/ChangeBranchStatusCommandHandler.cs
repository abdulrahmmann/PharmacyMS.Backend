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

namespace PharmacyMS.Application.Features.Branches.Commands.ChangeBranchStatus
{
    public sealed class ChangeBranchStatusCommandHandler(
        ICoreRepository<Branch> branchRepository,
        IBranchCacheService branchCacheService,
        IUnitOfWork unitOfWork,
        IValidator<ChangeBranchStatusRequest> validator,
        ILogger<ChangeBranchStatusCommandHandler> logger
        ) : ICommandHandler<ChangeBranchStatusCommand, BranchRowVersionResponse>
    {
        public async Task<ServiceOperationResult<BranchRowVersionResponse>> Handle(ChangeBranchStatusCommand command, CancellationToken cancellationToken)
        {
            var request = command.ChangeBranchStatusRequest;

            logger.LogDebug("ChangeBranchStatusCommandHandler is called with BranchId: {BranchId}, Status: {Status}", command.BranchId, request.Status);

            var result = new ServiceOperationResult<BranchRowVersionResponse>();

            if (command.BranchId <= 0)
            {
                logger.LogWarning("ChangeBranchStatus validation failed: invalid BranchId {BranchId}", command.BranchId);
                result.AddError(Error.Validation("Branch.Id", "Branch id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("ChangeBranchStatus validation failed for BranchId {BranchId}: {Errors}", command.BranchId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Branch.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var branch = await branchRepository.GetSingleAsync(
                new QueryOptions<Branch> { AsTracking = true, Predicate = b => b.Id == command.BranchId },
                cancellationToken);

            if (branch is null)
            {
                logger.LogWarning("ChangeBranchStatus failed: branch {BranchId} not found", command.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            if (branch.RowVersion is null || !branch.RowVersion.SequenceEqual(request.RowVersion))
            {
                logger.LogWarning("ChangeBranchStatus failed: branch {BranchId} row version mismatch", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            if (branch.Status == request.Status)
            {
                logger.LogWarning("ChangeBranchStatus failed: branch {BranchId} already has status {Status}", command.BranchId, request.Status);
                result.AddError(BranchErrors.StatusUnchanged);
                return result;
            }

            var previousStatus = branch.Status;

            branch.Status = request.Status;

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                logger.LogWarning("ChangeBranchStatus failed: branch {BranchId} was modified concurrently", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            await branchCacheService.RemoveAsync(branch.Id, cancellationToken);
            await branchCacheService.RemoveLookupAsync(cancellationToken);

            logger.LogInformation("Branch {BranchId} status changed from {PreviousStatus} to {Status}", branch.Id, previousStatus, branch.Status);

            result.Result = new BranchRowVersionResponse(branch.Id, branch.RowVersion);

            return result;
        }
    }
}
