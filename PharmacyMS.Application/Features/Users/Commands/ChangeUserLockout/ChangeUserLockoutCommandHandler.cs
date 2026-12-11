using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.ChangeUserLockout
{
    public sealed class ChangeUserLockoutCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        ILogger<ChangeUserLockoutCommandHandler> logger
        ) : ICommandHandler<ChangeUserLockoutCommand>
    {
        public async Task<ServiceOperationResult> Handle(ChangeUserLockoutCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("ChangeUserLockoutCommandHandler is called with UserId: {UserId}, Lock: {Lock}", command.UserId, command.Lock);

            var result = new ServiceOperationResult();

            if (command.UserId <= 0)
            {
                logger.LogWarning("ChangeUserLockout validation failed: invalid UserId {UserId}", command.UserId);
                result.AddError(Error.Validation("User.Id", "User id must be greater than 0."));
                return result;
            }

            if (command.Lock && currentUserService.UserId == command.UserId)
            {
                logger.LogWarning("LockUser blocked: user {UserId} tried to lock themselves", command.UserId);
                result.AddError(UserErrors.CannotLockSelf);
                return result;
            }

            var user = await userManager.FindByIdAsync(command.UserId.ToString());

            if (user is null)
            {
                logger.LogWarning("ChangeUserLockout failed: user {UserId} not found", command.UserId);
                result.AddError(UserErrors.NotFound);
                return result;
            }

            var isLockedOut = await userManager.IsLockedOutAsync(user);

            if (command.Lock && isLockedOut)
            {
                logger.LogWarning("LockUser failed: user {UserId} is already locked", command.UserId);
                result.AddError(UserErrors.AlreadyLocked);
                return result;
            }

            if (!command.Lock && !isLockedOut)
            {
                logger.LogWarning("UnlockUser failed: user {UserId} is not locked", command.UserId);
                result.AddError(UserErrors.NotLocked);
                return result;
            }

            var identityResult = command.Lock
                ? await LockAsync(user)
                : await UnlockAsync(user);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("Identity rejected lockout change for user {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Failure($"User.{e.Code}", e.Description)));
                return result;
            }

            logger.LogInformation("User {UserId} {Action} successfully", user.Id, command.Lock ? "locked" : "unlocked");

            return result;
        }

        #region Private Methods
        private async Task<IdentityResult> LockAsync(User user)
        {
            if (!user.LockoutEnabled)
            {
                var enableResult = await userManager.SetLockoutEnabledAsync(user, true);
                if (!enableResult.Succeeded)
                    return enableResult;
            }

            return await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        }

        private async Task<IdentityResult> UnlockAsync(User user)
        {
            var unlockResult = await userManager.SetLockoutEndDateAsync(user, null);
            if (!unlockResult.Succeeded)
                return unlockResult;

            return await userManager.ResetAccessFailedCountAsync(user);
        }
        #endregion
    }
}
