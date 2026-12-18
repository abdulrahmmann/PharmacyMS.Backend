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
        RoleManager<IdentityRole<int>> roleManager,
        ICoreRepository<UserType> userTypeRepository,
        IUserCacheService userCacheService,
        IUnitOfWork unitOfWork,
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

            var role = await roleManager.FindByIdAsync(request.RoleId.ToString());

            if (role is null)
                errors.Add(RoleErrors.NotFound);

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

            await unitOfWork.BeginTransactionAsync(cancellationToken);

            var identityResult = await userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                logger.LogWarning("Identity rejected update for user {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)));
                return result;
            }

            var roleErrors = await ReplaceRoleAsync(user, role!.Name!);

            if (roleErrors.Count > 0)
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                logger.LogWarning("UpdateUser failed: could not assign role {RoleId} to user {UserId}: {ErrorCodes}", request.RoleId, command.UserId, string.Join(", ", roleErrors.Select(e => e.Code)));
                result.AddErrors(roleErrors);
                return result;
            }

            await unitOfWork.CommitAsync(cancellationToken);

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

        private async Task<List<Error>> ReplaceRoleAsync(User user, string roleName)
        {
            var currentRoles = await userManager.GetRolesAsync(user);

            var roleUnchanged = currentRoles.Count == 1 && string.Equals(currentRoles[0], roleName, StringComparison.Ordinal);

            if (roleUnchanged)
                return [];

            if (currentRoles.Count > 0)
            {
                var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!removeResult.Succeeded)
                    return removeResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)).ToList();
            }

            var addResult = await userManager.AddToRoleAsync(user, roleName);

            if (!addResult.Succeeded)
                return addResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)).ToList();

            return [];
        }
        #endregion
    }
}
