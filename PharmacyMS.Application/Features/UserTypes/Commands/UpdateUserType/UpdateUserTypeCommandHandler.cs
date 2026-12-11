using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.UserTypes.Commands.UpdateUserType
{
    public sealed class UpdateUserTypeCommandHandler(
        ICoreRepository<UserType> userTypeRepository,
        ICoreRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        IUserCacheService userCacheService,
        IValidator<UpdateUserTypeRequest> validator,
        ILogger<UpdateUserTypeCommandHandler> logger
        ) : ICommandHandler<UpdateUserTypeCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateUserTypeCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateUserTypeRequest;

            logger.LogDebug("UpdateUserTypeCommandHandler is called with UserTypeId: {UserTypeId}", command.UserTypeId);

            var result = new ServiceOperationResult();

            if (command.UserTypeId <= 0)
            {
                logger.LogWarning("UpdateUserType validation failed: invalid UserTypeId {UserTypeId}", command.UserTypeId);
                result.AddError(Error.Validation("UserType.Id", "User type id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateUserType validation failed for UserTypeId {UserTypeId}: {Errors}", command.UserTypeId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"UserType.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var userType = await userTypeRepository.GetSingleAsync(
                new QueryOptions<UserType> { AsTracking = true, Predicate = t => t.Id == command.UserTypeId },
                cancellationToken);

            if (userType is null)
            {
                logger.LogWarning("UpdateUserType failed: user type {UserTypeId} not found", command.UserTypeId);
                result.AddError(UserTypeErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            if (await userTypeRepository.AnyAsync(t => t.Name == name && t.Id != command.UserTypeId, cancellationToken: cancellationToken))
            {
                logger.LogWarning("UpdateUserType failed: name {Name} already exists", name);
                result.AddError(UserTypeErrors.NameAlreadyExists);
                return result;
            }

            var nameChanged = !string.Equals(userType.Name, name, StringComparison.Ordinal);

            userType.Name = name;
            userType.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            userType.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            if (nameChanged)
                await InvalidateUsersOfTypeAsync(userType.Id, cancellationToken);

            logger.LogInformation("User type {UserTypeId} updated", userType.Id);

            return result;
        }

        #region Private Methods
        private async Task InvalidateUsersOfTypeAsync(int userTypeId, CancellationToken cancellationToken)
        {
            var users = await userRepository.GetListAsync(
                selector: u => new { u.Id, u.BranchId },
                options: new QueryOptions<User> { AsTracking = true, Predicate = u => u.UserTypeId == userTypeId },
                cancellationToken: cancellationToken);

            if (users.Count == 0)
                return;

            await userCacheService.InvalidateUsersAsync(users.Select(u => u.Id), users.Select(u => u.BranchId), cancellationToken);

            logger.LogInformation("Cleared {Count} cached users after renaming user type {UserTypeId}", users.Count, userTypeId);
        }
        #endregion
    }
}
