using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.BulkChangeUserActivation
{
    public sealed class BulkChangeUserActivationCommandHandler(
        ICoreRepository<User> userRepository,
        ICurrentUserService currentUserService,
        IUserCacheService userCacheService,
        IValidator<BulkUserIdsRequest> validator,
        ILogger<BulkChangeUserActivationCommandHandler> logger
        ) : IBulkCommandHandler<BulkChangeUserActivationCommand>
    {
        public async Task<BulkServiceOperationResult> Handle(BulkChangeUserActivationCommand command, CancellationToken cancellationToken)
        {
            var action = command.Activate ? "activate" : "deactivate";

            logger.LogDebug("BulkChangeUserActivationCommandHandler is called to {Action} {Count} users", action, command.BulkUserIdsRequest.UserIds?.Count ?? 0);

            var result = new BulkServiceOperationResult();

            var validationResult = await validator.ValidateAsync(command.BulkUserIdsRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("Bulk {Action} validation failed: {Errors}", action, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var userIds = command.BulkUserIdsRequest.UserIds.Distinct().ToList();
            result.Requested = userIds.Count;

            var users = await userRepository.GetListAsync(
                selector: u => new UserActivationState(u.Id, u.BranchId, u.ActivationOn != null),
                options: new QueryOptions<User> { Predicate = u => userIds.Contains(u.Id) },
                cancellationToken: cancellationToken);

            var usersById = users.ToDictionary(u => u.Id);
            var currentUserId = currentUserService.UserId;
            var toUpdate = new List<UserActivationState>();

            foreach (var userId in userIds)
            {
                if (!usersById.TryGetValue(userId, out var user))
                {
                    result.AddFailure(userId, UserErrors.NotFound);
                    continue;
                }

                if (!command.Activate && userId == currentUserId)
                {
                    result.AddFailure(userId, UserErrors.CannotDeactivateSelf);
                    continue;
                }

                if (command.Activate == user.IsActive)
                {
                    result.AddFailure(userId, command.Activate ? UserErrors.AlreadyActive : UserErrors.AlreadyInactive);
                    continue;
                }

                toUpdate.Add(user);
            }

            if (toUpdate.Count > 0)
            {
                var idsToUpdate = toUpdate.Select(u => u.Id).ToList();

                var affected = await userRepository.BulkChangeActivationAsync(idsToUpdate, command.Activate, currentUserService.UserName, cancellationToken);

                if (affected != idsToUpdate.Count)
                    logger.LogWarning("Bulk {Action}: expected {Expected} rows but updated {Affected} (changed concurrently)", action, idsToUpdate.Count, affected);

                result.AddSucceeded(idsToUpdate);

                await InvalidateCacheAsync(toUpdate, cancellationToken);
            }

            logger.LogInformation("Bulk {Action}: {Succeeded} of {Requested} users succeeded, {Failed} failed",
                action, result.Succeeded, result.Requested, result.Failed.Count);

            return result;
        }

        #region Private Methods
        private async Task InvalidateCacheAsync(IReadOnlyList<UserActivationState> users, CancellationToken cancellationToken)
        {
            foreach (var user in users)
                await userCacheService.RemoveAsync(user.Id, cancellationToken);

            foreach (var branchId in users.Select(u => u.BranchId).Distinct())
                await userCacheService.RemoveByBranchAsync(branchId, cancellationToken);
        }

        private sealed record UserActivationState(int Id, int BranchId, bool IsActive);
        #endregion
    }
}
