using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.DeleteUser
{
    public sealed class DeleteUserCommandHandler(
        UserManager<User> userManager,
        ICoreRepository<Branch> branchRepository,
        ICurrentUserService currentUserService,
        IUserCacheService userCacheService,
        ILogger<DeleteUserCommandHandler> logger
        ) : ICommandHandler<DeleteUserCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteUserCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteUserCommandHandler is called with UserId: {UserId}", command.UserId);

            var result = new ServiceOperationResult();

            if (command.UserId <= 0)
            {
                logger.LogWarning("DeleteUser validation failed: invalid UserId {UserId}", command.UserId);
                result.AddError(Error.Validation("User.Id", "User id must be greater than 0."));
                return result;
            }

            if (currentUserService.UserId == command.UserId)
            {
                logger.LogWarning("DeleteUser blocked: user {UserId} tried to delete themselves", command.UserId);
                result.AddError(UserErrors.CannotDeleteSelf);
                return result;
            }

            var user = await userManager.FindByIdAsync(command.UserId.ToString());

            if (user is null)
            {
                logger.LogWarning("DeleteUser failed: user {UserId} not found", command.UserId);
                result.AddError(UserErrors.NotFound);
                return result;
            }

            var isAssignedToBranch = await branchRepository.AnyAsync(
                predicate: b => b.ManagerUserId == command.UserId,
                cancellationToken: cancellationToken
            );

            if (isAssignedToBranch)
            {
                logger.LogWarning("DeleteUser blocked: user {UserId} is a branch manager", command.UserId);
                result.AddError(UserErrors.IsBranchManager);
                return result;
            }

            user.ActivationOn = null;
            user.ActivationBy = null;

            var identityResult = await userManager.DeleteAsync(user);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("Identity rejected delete for user {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Failure($"User.{e.Code}", e.Description)));
                return result;
            }

            await userCacheService.RemoveAsync(user.Id, cancellationToken);
            await userCacheService.RemoveByBranchAsync(user.BranchId, cancellationToken);

            logger.LogInformation("User {UserId} deleted successfully", user.Id);

            return result;
        }
    }
}
