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

namespace PharmacyMS.Application.Features.Users.Commands.BulkDeleteUsers
{
    public sealed class BulkDeleteUsersCommandHandler(
        ICoreRepository<User> userRepository,
        ICurrentUserService currentUserService,
        IUserCacheService userCacheService,
        IValidator<BulkUserIdsRequest> validator,
        ILogger<BulkDeleteUsersCommandHandler> logger
        ) : IBulkCommandHandler<BulkDeleteUsersCommand>
    {
        public async Task<BulkServiceOperationResult> Handle(BulkDeleteUsersCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("BulkDeleteUsersCommandHandler is called with {Count} users", command.BulkUserIdsRequest.UserIds?.Count ?? 0);

            var result = new BulkServiceOperationResult();

            var validationResult = await validator.ValidateAsync(command.BulkUserIdsRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("BulkDeleteUsers validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var userIds = command.BulkUserIdsRequest.UserIds.Distinct().ToList();
            result.Requested = userIds.Count;

            var users = await userRepository.GetListAsync(
                selector: u => new UserDeletionState(u.Id, u.BranchId, u.SoftDeletedOn != null),
                options: new QueryOptions<User>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = u => userIds.Contains(u.Id)
                },
                cancellationToken: cancellationToken);

            var usersById = users.ToDictionary(u => u.Id);
            var currentUserId = currentUserService.UserId;
            var toDelete = new List<UserDeletionState>();

            foreach (var userId in userIds)
            {
                if (!usersById.TryGetValue(userId, out var user))
                {
                    result.AddFailure(userId, UserErrors.NotFound);
                    continue;
                }

                if (user.IsDeleted)
                {
                    result.AddFailure(userId, UserErrors.AlreadyDeleted);
                    continue;
                }

                if (userId == currentUserId)
                {
                    result.AddFailure(userId, UserErrors.CannotDeleteSelf);
                    continue;
                }

                toDelete.Add(user);
            }

            if (toDelete.Count > 0)
            {
                var idsToDelete = toDelete.Select(u => u.Id).ToList();

                var affected = await userRepository.BulkSoftDeleteAsync(idsToDelete, currentUserService.UserName, cancellationToken);

                if (affected != idsToDelete.Count)
                    logger.LogWarning("BulkDeleteUsers: expected {Expected} rows but deleted {Affected} (changed concurrently)", idsToDelete.Count, affected);

                result.AddSucceeded(idsToDelete);

                await userCacheService.InvalidateUsersAsync(idsToDelete, toDelete.Select(u => u.BranchId), cancellationToken);
            }

            logger.LogInformation("BulkDeleteUsers: {Succeeded} of {Requested} users deleted, {Failed} failed",
                result.Succeeded, result.Requested, result.Failed.Count);

            return result;
        }
    }
}
