using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineBrands.Commands.CreateMedicineBrand
{
    public sealed class CreateMedicineBrandCommandHandler(
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateMedicineBrandRequest> validator,
        ILogger<CreateMedicineBrandCommandHandler> logger
        ) : ICommandHandler<CreateMedicineBrandCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateMedicineBrandCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateMedicineBrandRequest;

            logger.LogDebug("CreateMedicineBrandCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateMedicineBrand validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineBrand.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var existMedicineBrand = await medicineBrandRepository.AnyAsync(t => t.Name == name, cancellationToken: cancellationToken);

            if (existMedicineBrand)
            {
                logger.LogWarning("CreateMedicineBrand failed: name {Name} already exists", name);
                result.AddError(MedicineBrandErrors.NameDuplicate);
                return result;
            }

            var medicineBrand = new MedicineBrand
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim()
            };

            await medicineBrandRepository.AddAsync(medicineBrand, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine brand {MedicineBrandId} ({Name}) created", medicineBrand.Id, medicineBrand.Name);

            result.Result = medicineBrand.Id;
            return result;
        }
    }
}
