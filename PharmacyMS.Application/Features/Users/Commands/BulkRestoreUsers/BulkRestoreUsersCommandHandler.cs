using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.BulkRestoreUsers
{
    public sealed class BulkRestoreUsersCommandHandler(
        ICoreRepository<User> userRepository,
        ICoreRepository<Branch> branchRepository,
        ICoreRepository<UserType> userTypeRepository,
        ICurrentUserService currentUserService,
        IUserCacheService userCacheService,
        IValidator<BulkUserIdsRequest> validator,
        ILogger<BulkRestoreUsersCommandHandler> logger
        ) : IBulkCommandHandler<BulkRestoreUsersCommand>
    {
        public async Task<BulkServiceOperationResult> Handle(BulkRestoreUsersCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("BulkRestoreUsersCommandHandler is called with {Count} users", command.BulkUserIdsRequest.UserIds?.Count ?? 0);

            var result = new BulkServiceOperationResult();

            var validationResult = await validator.ValidateAsync(command.BulkUserIdsRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("BulkRestoreUsers validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var userIds = command.BulkUserIdsRequest.UserIds.Distinct().ToList();
            result.Requested = userIds.Count;

            var users = await userRepository.GetListAsync(
                selector: u => new UserRestoreState(u.Id, u.BranchId, u.UserTypeId, u.SoftDeletedOn != null),
                options: new QueryOptions<User>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = u => userIds.Contains(u.Id)
                },
                cancellationToken: cancellationToken);

            var usersById = users.ToDictionary(u => u.Id);
            var deletedUsers = users.Where(u => u.IsDeleted).ToList();

            var branchIds = deletedUsers.Select(u => u.BranchId).Distinct().ToList();
            var existingBranchIds = (await branchRepository.GetListAsync(
                selector: b => b.Id,
                options: new QueryOptions<Branch> { AsTracking = true, Predicate = b => branchIds.Contains(b.Id) },
                cancellationToken: cancellationToken)).ToHashSet();

            var userTypeIds = deletedUsers.Select(u => u.UserTypeId).Distinct().ToList();
            var existingUserTypeIds = (await userTypeRepository.GetListAsync(
                selector: t => t.Id,
                options: new QueryOptions<UserType> { AsTracking = true, Predicate = t => userTypeIds.Contains(t.Id) },
                cancellationToken: cancellationToken)).ToHashSet();

            var toRestore = new List<UserRestoreState>();

            foreach (var userId in userIds)
            {
                if (!usersById.TryGetValue(userId, out var user))
                {
                    result.AddFailure(userId, UserErrors.NotFound);
                    continue;
                }

                if (!user.IsDeleted)
                {
                    result.AddFailure(userId, UserErrors.NotDeleted);
                    continue;
                }

                if (!existingBranchIds.Contains(user.BranchId))
                {
                    result.AddFailure(userId, UserErrors.BranchNotFound);
                    continue;
                }

                if (!existingUserTypeIds.Contains(user.UserTypeId))
                {
                    result.AddFailure(userId, UserErrors.UserTypeNotFound);
                    continue;
                }

                toRestore.Add(user);
            }

            if (toRestore.Count > 0)
            {
                var idsToRestore = toRestore.Select(u => u.Id).ToList();

                var affected = await userRepository.BulkRestoreAsync(idsToRestore, currentUserService.UserName, cancellationToken);

                if (affected != idsToRestore.Count)
                    logger.LogWarning("BulkRestoreUsers: expected {Expected} rows but restored {Affected} (changed concurrently)", idsToRestore.Count, affected);

                result.AddSucceeded(idsToRestore);

                await userCacheService.InvalidateUsersAsync(idsToRestore, toRestore.Select(u => u.BranchId), cancellationToken);
            }

            logger.LogInformation("BulkRestoreUsers: {Succeeded} of {Requested} users restored (inactive), {Failed} failed",
                result.Succeeded, result.Requested, result.Failed.Count);

            return result;
        }
    }
}
