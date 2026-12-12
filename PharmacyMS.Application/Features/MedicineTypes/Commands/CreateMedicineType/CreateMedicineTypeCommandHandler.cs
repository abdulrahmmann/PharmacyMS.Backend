using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineTypes.Commands.CreateMedicineType
{
    public sealed class CreateMedicineTypeCommandHandler(
        ICoreRepository<MedicineType> medicineTypeRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateMedicineTypeRequest> validator,
        ILogger<CreateMedicineTypeCommandHandler> logger
        ) : ICommandHandler<CreateMedicineTypeCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateMedicineTypeCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateMedicineTypeRequest;

            logger.LogDebug("CreateMedicineTypeCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateMedicineType validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineType.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var existMedicineType = await medicineTypeRepository.AnyAsync(t => t.Name == name, cancellationToken: cancellationToken);

            if (existMedicineType)
            {
                logger.LogWarning("CreateMedicineType failed: name {Name} already exists", name);
                result.AddError(MedicineTypeErrors.NameDuplicate);
                return result;
            }

            var medicineType = new MedicineType
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
                ActivationOn = DateTimeOffset.UtcNow
            };

            await medicineTypeRepository.AddAsync(medicineType, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine type {MedicineTypeId} ({Name}) created", medicineType.Id, medicineType.Name);

            result.Result = medicineType.Id;
            return result;
        }
    }
}
