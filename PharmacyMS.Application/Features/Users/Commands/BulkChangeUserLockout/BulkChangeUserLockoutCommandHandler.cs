using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.BulkChangeUserLockout
{
    public sealed class BulkChangeUserLockoutCommandHandler(
        ICoreRepository<User> userRepository,
        ICurrentUserService currentUserService,
        IValidator<BulkUserIdsRequest> validator,
        ILogger<BulkChangeUserLockoutCommandHandler> logger
        ) : IBulkCommandHandler<BulkChangeUserLockoutCommand>
    {
        public async Task<BulkServiceOperationResult> Handle(BulkChangeUserLockoutCommand command, CancellationToken cancellationToken)
        {
            var action = command.Lock ? "lock" : "unlock";

            logger.LogDebug("BulkChangeUserLockoutCommandHandler is called to {Action} {Count} users", action, command.BulkUserIdsRequest.UserIds?.Count ?? 0);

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

            var now = DateTimeOffset.UtcNow;

            var users = await userRepository.GetListAsync(
                selector: u => new UserLockoutState(u.Id, u.LockoutEnabled && u.LockoutEnd != null && u.LockoutEnd > now),
                options: new QueryOptions<User> { AsTracking = true, Predicate = u => userIds.Contains(u.Id) },
                cancellationToken: cancellationToken);

            var usersById = users.ToDictionary(u => u.Id);
            var currentUserId = currentUserService.UserId;
            var idsToChange = new List<int>();

            foreach (var userId in userIds)
            {
                if (!usersById.TryGetValue(userId, out var user))
                {
                    result.AddFailure(userId, UserErrors.NotFound);
                    continue;
                }

                if (command.Lock && userId == currentUserId)
                {
                    result.AddFailure(userId, UserErrors.CannotLockSelf);
                    continue;
                }

                if (command.Lock && user.IsLockedOut)
                {
                    result.AddFailure(userId, UserErrors.AlreadyLocked);
                    continue;
                }

                if (!command.Lock && !user.IsLockedOut)
                {
                    result.AddFailure(userId, UserErrors.NotLocked);
                    continue;
                }

                idsToChange.Add(userId);
            }

            if (idsToChange.Count > 0)
            {
                var affected = await userRepository.BulkChangeLockoutAsync(idsToChange, command.Lock, currentUserService.UserName, cancellationToken);

                if (affected != idsToChange.Count)
                    logger.LogWarning("Bulk {Action}: expected {Expected} rows but updated {Affected} (changed concurrently)", action, idsToChange.Count, affected);

                result.AddSucceeded(idsToChange);
            }

            logger.LogInformation("Bulk {Action}: {Succeeded} of {Requested} users succeeded, {Failed} failed",
                action, result.Succeeded, result.Requested, result.Failed.Count);

            return result;
        }
    }
}
