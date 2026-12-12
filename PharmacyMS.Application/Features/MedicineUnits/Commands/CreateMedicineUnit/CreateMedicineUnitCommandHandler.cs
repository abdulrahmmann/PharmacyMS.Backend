using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.CreateMedicineUnit
{
    public sealed class CreateMedicineUnitCommandHandler(
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateMedicineUnitRequest> validator,
        ILogger<CreateMedicineUnitCommandHandler> logger
        ) : ICommandHandler<CreateMedicineUnitCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateMedicineUnitCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateMedicineUnitRequest;

            logger.LogDebug("CreateMedicineUnitCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateMedicineUnit validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineUnit.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await medicineUnitRepository.AnyAsync(
                predicate: d => d.Name == name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("CreateMedicineUnit failed: name {Name} already exists", name);
                result.AddError(MedicineUnitErrors.NameDuplicate);
                return result;
            }

            var medicineUnit = new MedicineUnit
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
            };

            await medicineUnitRepository.AddAsync(medicineUnit, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine unit {MedicineUnitId} ({Name}) created", medicineUnit.Id, medicineUnit.Name);

            result.Result = medicineUnit.Id;
            return result;
        }
    }
}
