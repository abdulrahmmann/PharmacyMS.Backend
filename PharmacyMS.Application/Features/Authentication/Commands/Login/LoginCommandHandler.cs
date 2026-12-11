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
            logger.LogDebug("Login Command Handler is called with parameter email: {Email}", command.LoginRequest.Email);

            var result = new ServiceOperationResult<LoginResponse>();

            var request = command.LoginRequest;

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("Login validation failed for email: {Email}", request.Email);
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Login.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                logger.LogWarning("Login failed: user {Email} not found", request.Email);
                result.AddError(UserErrors.InvalidCredentials);
                return result;
            }

            if (await userManager.IsLockedOutAsync(user))
            {
                logger.LogWarning("Login blocked: user: {UserId} is locked out until lockoutEnd: {LockoutEnd}", user.Id, user.LockoutEnd);
                result.AddError(UserErrors.LockedOut);
                return result;
            }

            if (!await userManager.CheckPasswordAsync(user, request.Password))
            {
                await userManager.AccessFailedAsync(user);

                logger.LogWarning("Login failed: user {UserId} invalid password", user.Id);
                result.AddError(UserErrors.InvalidCredentials);
                return result;
            }

            if (user.ActivationOn is null)
            {
                logger.LogWarning("Login failed: user {UserId} is inactive", user.Id);
                result.AddError(UserErrors.Inactive);
                return result;
            }

            await userManager.ResetAccessFailedCountAsync(user);

            var accessToken = tokenService.GenerateAccessToken(user);
            var refreshToken = tokenService.GenerateRefreshToken();

            logger.LogInformation("User {UserId} logged in successfully", user.Id);

            result.Result = new LoginResponse(
                accessToken.Token,
                accessToken.AccessTokenExpiresAt,
                refreshToken.Token,
                refreshToken.AccessTokenExpiresAt);

            return result;
        }
    }
}