using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Authentication.Commands.Login
{
    public class LoginCommandHandler(
        UserManager<User> userManager,
        ITokenService tokenService,
        IValidator<LoginRequest> validator,
        ILogger<LoginCommandHandler> logger
        ) : ICommandHandler<LoginCommand, LoginResponse>
    {
        public async Task<ServiceOperationResult<LoginResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug($"Login Command Handler is called with parameter email: {command.LoginRequest.Email}");

            var result = new ServiceOperationResult<LoginResponse>();

            var request = command.LoginRequest;

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning($"Login validation failed for email: {request.Email}");
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Login.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                logger.LogWarning($"Login failed: user {request.Email} not found");
                result.AddError(UserErrors.InvalidCredentials);
                return result;
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                logger.LogWarning($"Login blocked: user: {user.Id} is locked out until lockoutEnd: {user.LockoutEnd}");
                result.AddError(UserErrors.LockedOut);
                return result;
            }

            if (!await userManager.CheckPasswordAsync(user, request.Password))
            {
                await userManager.AccessFailedAsync(user);

                logger.LogWarning($"Login failed: user {user.Id} invalid password");
                result.AddError(UserErrors.InvalidCredentials);
                return result;
            }

            if (user.ActivationOn is null)
            {
                logger.LogWarning($"Login failed: user {user.Id} is inactive");
                result.AddError(UserErrors.Inactive);
                return result;
            }

            await userManager.ResetAccessFailedCountAsync(user);

            var accessToken = tokenService.GenerateAccessToken(user);
            var refreshToken = tokenService.GenerateRefreshToken();

            logger.LogInformation($"User {user.Id} logged in successfully");

            result.Result = new LoginResponse(
                accessToken.Token,
                accessToken.AccessTokenExpiresAt,
                refreshToken.Token,
                refreshToken.AccessTokenExpiresAt);

            return result;
        }
    }
}