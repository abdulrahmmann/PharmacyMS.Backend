using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Authentication.Commands.ChangePassword
{
    public class ChangePasswordCommandHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        IValidator<ChangePasswordRequest> validator,
        ILogger<ChangePasswordCommandHandler> logger
        ) : ICommandHandler<ChangePasswordCommand>
    {
        public async Task<ServiceOperationResult> Handle(ChangePasswordCommand command, CancellationToken cancellationToken)
        {
            var request = command.ChangePasswordRequest;
            var userId = currentUserService.UserId;

            logger.LogDebug("ChangePasswordCommandHandler is called for UserId: {UserId}", userId);

            var result = new ServiceOperationResult();

            if (userId is null)
            {
                logger.LogWarning("ChangePassword failed: no user id in token");
                result.AddError(UserErrors.Unauthenticated);
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("ChangePassword validation failed for UserId {UserId}: {Errors}", userId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var user = await userManager.FindByIdAsync(userId.Value.ToString());

            if (user is null)
            {
                logger.LogWarning("ChangePassword failed: user {UserId} not found", userId);
                result.AddError(UserErrors.Unauthenticated);
                return result;
            }

            var identityResult = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.ConfirmNewPassword);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("ChangePassword failed for UserId {UserId}: {ErrorCodes}", userId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));

                if (identityResult.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
                {
                    result.AddError(UserErrors.InvalidCurrentPassword);
                    return result;
                }

                result.AddErrors(identityResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)));
                return result;
            }

            logger.LogInformation("User {UserId} changed their password", userId);

            return result;
        }
    }
}
