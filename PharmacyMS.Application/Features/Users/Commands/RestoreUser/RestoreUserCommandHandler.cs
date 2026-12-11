using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Users.Commands.RestoreUser
{
    public sealed class RestoreUserCommandHandler(
        UserManager<User> userManager,
        ICoreRepository<Branch> branchRepository,
        ICoreRepository<UserType> userTypeRepository,
        IUserCacheService userCacheService,
        ILogger<RestoreUserCommandHandler> logger
        ) : ICommandHandler<RestoreUserCommand>
    {
        public async Task<ServiceOperationResult> Handle(RestoreUserCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("RestoreUserCommandHandler is called with UserId: {UserId}", command.UserId);

            var result = new ServiceOperationResult();

            if (command.UserId <= 0)
            {
                logger.LogWarning("RestoreUser validation failed: invalid UserId {UserId}", command.UserId);
                result.AddError(Error.Validation("User.Id", "User id must be greater than 0."));
                return result;
            }

            var user = await userManager.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Id == command.UserId && u.SoftDeletedOn != null, cancellationToken);

            if (user is null)
            {
                logger.LogWarning("RestoreUser failed: deleted user {UserId} not found", command.UserId);
                result.AddError(UserErrors.NotFound);
                return result;
            }

            var errors = await ValidateBusinessRulesAsync(user, cancellationToken);

            if (errors.Count > 0)
            {
                logger.LogWarning("RestoreUser failed for UserId {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", errors.Select(e => e.Code)));
                result.AddErrors(errors);
                return result;
            }

            user.SoftDeletedOn = null;
            user.SoftDeletedBy = null;

            var identityResult = await userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("Identity rejected restore for user {UserId}: {ErrorCodes}", command.UserId, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Failure($"User.{e.Code}", e.Description)));
                return result;
            }

            await userCacheService.RemoveAsync(user.Id, cancellationToken);
            await userCacheService.RemoveByBranchAsync(user.BranchId, cancellationToken);

            logger.LogInformation("User {UserId} restored successfully (inactive)", user.Id);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(User user, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await userManager.Users.AnyAsync(u => u.NationalId == user.NationalId && u.Id != user.Id, cancellationToken))
                errors.Add(UserErrors.NationalIdAlreadyExists);

            if (await userManager.Users.AnyAsync(u => u.NormalizedEmail == user.NormalizedEmail && u.Id != user.Id, cancellationToken))
                errors.Add(UserErrors.EmailAlreadyExists);

            if (!await branchRepository.AnyAsync(b => b.Id == user.BranchId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.BranchNotFound);

            if (!await userTypeRepository.AnyAsync(t => t.Id == user.UserTypeId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.UserTypeNotFound);

            return errors;
        }
        #endregion
    }
}
