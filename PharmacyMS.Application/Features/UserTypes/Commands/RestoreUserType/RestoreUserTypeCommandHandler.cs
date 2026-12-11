using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.UserTypes.Commands.RestoreUserType
{
    public sealed class RestoreUserTypeCommandHandler(
        ICoreRepository<UserType> userTypeRepository,
        IUnitOfWork unitOfWork,
        ILogger<RestoreUserTypeCommandHandler> logger
        ) : ICommandHandler<RestoreUserTypeCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreUserTypeCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreUserTypeCommandHandler is called with UserTypeId: {UserTypeId}", command.UserTypeId);

            var result = new ServiceOperationResult();

            if (command.UserTypeId <= 0)
            {
                logger.LogWarning("RestoreUserType validation failed: invalid UserTypeId {UserTypeId}", command.UserTypeId);
                result.AddError(Error.Validation("UserType.Id", "User type id must be greater than 0."));
                return result;
            }

            var userType = await userTypeRepository.GetSingleAsync(
                new QueryOptions<UserType>
                {
                    AsTracking = true,
                    IncludeSoftDeletion = true,
                    Predicate = t => t.Id == command.UserTypeId && t.SoftDeletedOn != null
                },
                cancellationToken);

            if (userType is null)
            {
                logger.LogWarning("RestoreUserType failed: deleted user type {UserTypeId} not found", command.UserTypeId);
                result.AddError(UserTypeErrors.NotFound);
                return result;
            }

            if (await userTypeRepository.AnyAsync(t => t.Name == userType.Name, cancellationToken: cancellationToken))
            {
                logger.LogWarning("RestoreUserType failed: name {Name} is now used by another user type", userType.Name);
                result.AddError(UserTypeErrors.NameAlreadyExists);
                return result;
            }

            userType.SoftDeletedOn = null;
            userType.SoftDeletedBy = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User type {UserTypeId} restored", userType.Id);

            return result;
        }
    }
}
