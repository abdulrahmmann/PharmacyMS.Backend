using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.UpdateUser
{
    public sealed class UpdateUserCommandHandler(
        UserManager<User> userManager,
        ICoreRepository<UserType> userTypeRepository,
        IUserCacheService userCacheService,
        IValidator<UpdateUserRequest> validator,
        ILogger<UpdateUserCommandHandler> logger
        ) : ICommandHandler<UpdateUserCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateUserRequest;

            logger.LogDebug("UpdateUserCommandHandler is called with UserId: {UserId}", command.UserId);

            var result = new ServiceOperationResult();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateUser validation failed for UserId {UserId}: {Errors}", command.UserId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var user = await userManager.FindByIdAsync(command.UserId.ToString());

            if (user is null)
            {
                logger.LogWarning("UpdateUser failed: user {UserId} not found", command.UserId);
                result.AddError(UserErrors.NotFound);
                return result;
            }

            var errors = await ValidateBusinessRulesAsync(command.UserId, request, cancellationToken);

            if (errors.Count > 0)
            {
                logger.LogWarning("UpdateUser failed for UserId {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", errors.Select(e => e.Code)));
                result.AddErrors(errors);
                return result;
            }

            user.FullName = request.FullName;
            user.PhoneNumber = request.PhoneNumber;
            user.Gender = request.Gender;
            user.DateOfBirth = request.DateOfBirth;
            user.HireDate = request.HireDate;
            user.TerminationDate = request.TerminationDate;
            user.ProfileImageUrl = request.ProfileImageUrl;
            user.NationalId = request.NationalId;
            user.Address = request.Address;
            user.UserTypeId = request.UserTypeId;

            var identityResult = await userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("Identity rejected update for user {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)));
                return result;
            }

            await userCacheService.RemoveAsync(user.Id, cancellationToken);
            await userCacheService.RemoveByBranchAsync(user.BranchId, cancellationToken);

            logger.LogInformation("User {UserId} updated successfully", user.Id);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await userManager.Users.AnyAsync(u => u.NationalId == request.NationalId && u.Id != userId, cancellationToken))
                errors.Add(UserErrors.NationalIdAlreadyExists);

            if (!await userTypeRepository.AnyAsync(t => t.Id == request.UserTypeId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.UserTypeNotFound);

            return errors;
        }
        #endregion
    }
}
