using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Branches;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.Authentication.Commands.Register
{
    public sealed class RegisterCommandHandler(
        UserManager<User> userManager,
        ICoreRepository<UserType> userTypeRepository,
        ICoreRepository<Branch> branchRepository,
        IValidator<RegisterRequest> validator,
        ILogger<RegisterCommandHandler> logger
        ) : ICommandHandler<RegisterCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("Register Command Handler is called with parameter email: {Email}", command.RegisterRequest.Email);

            var result = new ServiceOperationResult<int>();

            var request = command.RegisterRequest;

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"User.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var errors = await ValidateBusinessRulesAsync(request, cancellationToken);

            if (errors.Count > 0)
            {
                logger.LogWarning("Register failed for {Email}: {ErrorCodes}", request.Email, string.Join(", ", errors.Select(e => e.Code)));
                result.AddErrors(errors);
                return result;
            }

            var existingUser = await userManager.FindByEmailAsync(request.Email);

            if (existingUser is not null)
            {
                logger.LogWarning("Register failed for {Email}: Email already exists", request.Email);
                result.AddError(UserErrors.EmailAlreadyExists);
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
                HireDate = DateOnly.FromDateTime(now.UtcDateTime),
                NationalId = request.NationalId,
                Address = request.Address,
                UserTypeId = request.UserTypeId,
                BranchId = request.BranchId,
                ActivationOn = now
            };

            var identityResult = await userManager.CreateAsync(user, request.Password);

            if (!identityResult.Succeeded)
            {
                logger.LogWarning("Identity rejected user {Email}: {ErrorCodes}", request.Email, string.Join(", ", identityResult.Errors.Select(e => e.Code)));
                result.AddErrors(identityResult.Errors.Select(e => Error.Validation($"User.{e.Code}", e.Description)));
                return result;
            }

            logger.LogInformation("User {UserId} registered with type {UserTypeId}", user.Id, user.UserTypeId);

            result.Result = user.Id;
            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateBusinessRulesAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            if (await userManager.FindByEmailAsync(request.Email) is not null)
                errors.Add(UserErrors.EmailAlreadyExists);

            if (await userManager.Users.AnyAsync(u => u.NationalId == request.NationalId, cancellationToken))
                errors.Add(UserErrors.NationalIdAlreadyExists);

            if (!await userTypeRepository.AnyAsync(t => t.Id == request.UserTypeId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.UserTypeNotFound);

            if (!await branchRepository.AnyAsync(b => b.Id == request.BranchId, cancellationToken: cancellationToken))
                errors.Add(UserErrors.BranchNotFound);

            return errors;
        }
        #endregion
    }
}
