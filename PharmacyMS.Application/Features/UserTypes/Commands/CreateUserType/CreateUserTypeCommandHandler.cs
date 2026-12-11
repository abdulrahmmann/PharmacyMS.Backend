using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Users.Entities;
using PharmacyMS.Domain.Users.Errors;

namespace PharmacyMS.Application.Features.UserTypes.Commands.CreateUserType
{
    public sealed class CreateUserTypeCommandHandler(
        ICoreRepository<UserType> userTypeRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateUserTypeRequest> validator,
        ILogger<CreateUserTypeCommandHandler> logger
        ) : ICommandHandler<CreateUserTypeCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateUserTypeCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateUserTypeRequest;

            logger.LogDebug("CreateUserTypeCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateUserType validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"UserType.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            if (await userTypeRepository.AnyAsync(t => t.Name == name, cancellationToken: cancellationToken))
            {
                logger.LogWarning("CreateUserType failed: name {Name} already exists", name);
                result.AddError(UserTypeErrors.NameAlreadyExists);
                return result;
            }

            var userType = new UserType
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim()
            };

            await userTypeRepository.AddAsync(userType, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("User type {UserTypeId} ({Name}) created", userType.Id, userType.Name);

            result.Result = userType.Id;
            return result;
        }
    }
}
