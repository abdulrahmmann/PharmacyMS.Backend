using FluentValidation;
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

namespace PharmacyMS.Application.Features.Users.Commands.CreateUser
{
    public sealed class CreateUserCommandHandler(
        UserManager<User> userManager,
        RoleManager<IdentityRole<int>> roleManager,
        ICoreRepository<UserType> userTypeRepository,
        ICoreRepository<Branch> branchRepository,
        IUserCacheService userCacheService,
        IUnitOfWork unitOfWork,
        IValidator<CreateUserRequest> validator,
        ILogger<CreateUserCommandHandler> logger
        ) : ICommandHandler<CreateUserCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateUserRequest;

            logger.LogDebug("CreateUserCommandHandler is called with Email: {Email}, BranchId: {BranchId}", request.Email, command.BranchId);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateUser validation failed for {Email}: {Errors}", request.Email, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var errors = await ValidateBusinessRulesAsync(command.BranchId, request, cancellationToken);

            var role = await roleManager.FindByIdAsync(request.RoleId.ToString());

            if (role is null)
                errors.Add(RoleErrors.NotFound);

            if (errors.Count > 0)
            {
                logger.LogWarning("CreateUser failed for {Email}: {ErrorCodes}", request.Email, string.Join(", ", errors.Select(e => e.Code)));
                result.AddErrors(errors);
                return result;
            }

            var now = DateTimeOffset.UtcNow;

            var user = new User
            {
                UserName = request.Email,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                FullName = request.FullName,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth,
                HireDate = request.HireDate ?? DateOnly.FromDateTime(now.UtcDateTime),
                NationalId = request.NationalId,
                Address = request.Address,
                UserTypeId = request.UserTypeId,
                BranchId = command.BranchId,
                ActivationOn = now
            };

            await unitOfWork.BeginTransactionAsync(cancellationToken);

            var identityResult = await userManager.CreateAsync(user, request.Password);

            if (!identityResult.Succeeded)
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                logger.LogWarning("Identity rejected user {Email}: {ErrorCodes}", request.Email, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)));
                return result;
            }

            var addRoleResult = await userManager.AddToRoleAsync(user, role!.Name!);

            if (!addRoleResult.Succeeded)
            {
                await unitOfWork.RollbackAsync(cancellationToken);
                logger.LogWarning("CreateUser failed: could not assign role {RoleId} to {Email}: {ErrorCodes}", request.RoleId, request.Email, string.Join(", ", addRoleResult.Errors.Select(e => e.Code)));
                result.AddErrors(addRoleResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)));
                return result;
            }

            await unitOfWork.CommitAsync(cancellationToken);

            await userCacheService.RemoveByBranchAsync(user.BranchId, cancellationToken);
            await userCacheService.RemoveAllAsync(cancellationToken);

            logger.LogInformation("User {UserId} created in branch {BranchId} with type {UserTypeId} and role {RoleId}", user.Id, user.BranchId, user.UserTypeId, request.RoleId);

            result.Result = user.Id;
            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(int branchId, CreateUserRequest request, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await userManager.FindByEmailAsync(request.Email) is not null)
                errors.Add(UserErrors.EmailAlreadyExists);

            if (await userManager.Users.AnyAsync(u => u.NationalId == request.NationalId, cancellationToken))
                errors.Add(UserErrors.NationalIdAlreadyExists);

            if (!await userTypeRepository.AnyAsync(t => t.Id == request.UserTypeId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.UserTypeNotFound);

            if (!await branchRepository.AnyAsync(b => b.Id == branchId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.BranchNotFound);

            return errors;
        }
        #endregion
    }
}
