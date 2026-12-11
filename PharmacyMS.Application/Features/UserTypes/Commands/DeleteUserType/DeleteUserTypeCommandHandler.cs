using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.UserTypes.Commands.DeleteUserType
{
    public sealed class DeleteUserTypeCommandHandler(
        ICoreRepository<UserType> userTypeRepository,
        ICoreRepository<User> userRepository,
        IUnitOfWork unitOfWork,
        ILogger<DeleteUserTypeCommandHandler> logger
        ) : ICommandHandler<DeleteUserTypeCommand>
    {
        public async Task<ServiceOperationResult> Handle(DeleteUserTypeCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("DeleteUserTypeCommandHandler is called with UserTypeId: {UserTypeId}", command.UserTypeId);

            var result = new ServiceOperationResult();

            if (command.UserTypeId <= 0)
            {
                logger.LogWarning("DeleteUserType validation failed: invalid UserTypeId {UserTypeId}", command.UserTypeId);
                result.AddError(Error.Validation("UserType.Id", "User type id must be greater than 0."));
                return result;
            }

            var userType = await userTypeRepository.GetSingleAsync(
                new QueryOptions<UserType> { AsTracking = true, Predicate = t => t.Id == command.UserTypeId },
                cancellationToken);

            if (userType is null)
            {
                logger.LogWarning("DeleteUserType failed: user type {UserTypeId} not found", command.UserTypeId);
                result.AddError(UserTypeErrors.NotFound);
                return result;
            }

            if (await userRepository.AnyAsync(u => u.UserTypeId == command.UserTypeId, cancellationToken: cancellationToken))
            {
                logger.LogWarning("DeleteUserType blocked: user type {UserTypeId} is assigned to users", command.UserTypeId);
                result.AddError(UserTypeErrors.InUse);
                return result;
            }

            userTypeRepository.Remove(userType);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User type {UserTypeId} deleted", userType.Id);

            return result;
        }
    }
}
