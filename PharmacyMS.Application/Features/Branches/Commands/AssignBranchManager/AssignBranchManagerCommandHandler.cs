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
using PharmacyMS.Domain.Users;

namespace PharmacyMS.Application.Features.Branches.Commands.AssignBranchManager
{
    public sealed class AssignBranchManagerCommandHandler(
        ICoreRepository<Branch> branchRepository,
        ICoreRepository<User> userRepository,
        IBranchCacheService branchCacheService,
        IUnitOfWork unitOfWork,
        IValidator<AssignBranchManagerRequest> validator,
        ILogger<AssignBranchManagerCommandHandler> logger
        ) : ICommandHandler<AssignBranchManagerCommand, BranchRowVersionResponse>
    {
        public async Task<ServiceOperationResult<BranchRowVersionResponse>> Handle(AssignBranchManagerCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("AssignBranchManagerCommandHandler is called with BranchId: {BranchId}, ManagerUserId: {ManagerUserId}", command.BranchId, command.AssignBranchManagerRequest.ManagerUserId);

            var request = command.AssignBranchManagerRequest;

            var result = new ServiceOperationResult<BranchRowVersionResponse>();

            if (command.BranchId <= 0)
            {
                logger.LogWarning("AssignBranchManager validation failed: invalid BranchId {BranchId}", command.BranchId);
                result.AddError(Error.Validation("Branch.Id", "Branch id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("AssignBranchManager validation failed for BranchId {BranchId}: {Errors}", command.BranchId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Branch.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var branch = await branchRepository.GetSingleAsync(
                new QueryOptions<Branch> { AsTracking = true, Predicate = b => b.Id == command.BranchId },
                cancellationToken);

            if (branch is null)
            {
                logger.LogWarning("AssignBranchManager failed: branch {BranchId} not found", command.BranchId);
                result.AddError(BranchErrors.NotFound);
                return result;
            }

            if (branch.RowVersion is null || !branch.RowVersion.SequenceEqual(request.RowVersion))
            {
                logger.LogWarning("AssignBranchManager failed: branch {BranchId} row version mismatch", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            if (branch.ManagerUserId.HasValue)
            {
                logger.LogWarning("AssignBranchManager failed: branch {BranchId} already has manager {CurrentManagerUserId}", command.BranchId, branch.ManagerUserId);
                result.AddError(BranchErrors.HasManager);
                return result;
            }

            if (branch.ManagerUserId == request.ManagerUserId)
            {
                logger.LogWarning("AssignBranchManager failed: user {ManagerUserId} is already manager of branch {BranchId}", request.ManagerUserId, command.BranchId);
                result.AddError(BranchErrors.ManagerAlreadyAssigned);
                return result;
            }

            var errors = await ValidateManagerAsync(command.BranchId, request.ManagerUserId, cancellationToken);

            if (errors.Count > 0)
            {
                logger.LogWarning("AssignBranchManager failed for BranchId {BranchId}: {ErrorCodes}", command.BranchId, string.Join(", ", errors.Select(e => e.Code)));
                result.AddErrors(errors);
                return result;
            }

            branch.ManagerUserId = request.ManagerUserId;

            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                logger.LogWarning("AssignBranchManager failed: branch {BranchId} was modified concurrently", command.BranchId);
                result.AddError(BranchErrors.ConcurrencyConflict);
                return result;
            }

            await branchCacheService.RemoveAsync(branch.Id, cancellationToken);

            logger.LogInformation("User {ManagerUserId} assigned as manager of branch {BranchId}", request.ManagerUserId, branch.Id);

            result.Result = new BranchRowVersionResponse(branch.Id, branch.RowVersion);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateManagerAsync(int branchId, int managerUserId, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            var manager = await userRepository.GetSingleAsync(
                selector: u => new { u.BranchId, u.ActivationOn },
                options: new QueryOptions<User> { Predicate = u => u.Id == managerUserId },
                cancellationToken: cancellationToken);

            if (manager is null)
            {
                errors.Add(BranchErrors.ManagerNotFound);
                return errors;
            }

            if (manager.BranchId != branchId)
                errors.Add(BranchErrors.ManagerNotInBranch);

            if (manager.ActivationOn is null)
                errors.Add(BranchErrors.ManagerInactive);

            if (await branchRepository.AnyAsync(b => b.ManagerUserId == managerUserId && b.Id != branchId, cancellationToken: cancellationToken))
                errors.Add(BranchErrors.ManagerOfAnotherBranch);

            return errors;
        }
        #endregion
    }
}
