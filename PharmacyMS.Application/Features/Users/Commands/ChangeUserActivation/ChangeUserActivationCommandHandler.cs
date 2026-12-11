using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.ChangeUserActivation
{
    public sealed class ChangeUserActivationCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        IUserCacheService userCacheService,
        ILogger<ChangeUserActivationCommandHandler> logger
        ) : ICommandHandler<ChangeUserActivationCommand>
    {
        public async Task<ServiceOperationResult> Handle(ChangeUserActivationCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("ChangeUserActivationCommandHandler is called with UserId: {UserId}, Activate: {Activate}", command.UserId, command.Activate);

            var result = new ServiceOperationResult();

            if (command.UserId <= 0)
            {
                logger.LogWarning("ChangeUserActivation validation failed: invalid UserId {UserId}", command.UserId);
                result.AddError(Error.Validation("User.Id", "User id must be greater than 0."));
                return result;
            }

            if (!command.Activate && currentUserService.UserId == command.UserId)
            {
                logger.LogWarning("DeactivateUser blocked: user {UserId} tried to deactivate themselves", command.UserId);
                result.AddError(UserErrors.CannotDeactivateSelf);
                return result;
            }

            var user = await userManager.FindByIdAsync(command.UserId.ToString());

            if (user is null)
            {
                logger.LogWarning("ChangeUserActivation failed: user {UserId} not found", command.UserId);
                result.AddError(UserErrors.NotFound);
                return result;
            }

            var isActive = user.ActivationOn is not null;

            if (command.Activate && isActive)
            {
                logger.LogWarning("ActivateUser failed: user {UserId} is already active", command.UserId);
                result.AddError(UserErrors.AlreadyActive);
                return result;
            }

            if (!command.Activate && !isActive)
            {
                logger.LogWarning("DeactivateUser failed: user {UserId} is already inactive", command.UserId);
                result.AddError(UserErrors.AlreadyInactive);
                return result;
            }

            if (command.Activate)
            {
                user.ActivationOn = DateTimeOffset.UtcNow;
                user.ActivationBy = currentUserService.UserName;
            }
            else
            {
                user.ActivationOn = null;
                user.ActivationBy = null;
            }

            var identityResult = await userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("Identity rejected activation change for user {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Failure($"User.{e.Code}", e.Description)));
                return result;
            }

            await userCacheService.RemoveAsync(user.Id, cancellationToken);
            await userCacheService.RemoveByBranchAsync(user.BranchId, cancellationToken);

            logger.LogInformation("User {UserId} {Action} successfully", user.Id, command.Activate ? "activated" : "deactivated");

            return result;
        }
    }
}
