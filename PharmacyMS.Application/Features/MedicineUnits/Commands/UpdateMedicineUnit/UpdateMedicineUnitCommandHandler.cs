using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineUnits.Commands.UpdateMedicineUnit
{
    public sealed class UpdateMedicineUnitCommandHandler(
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateMedicineUnitRequest> validator,
        ILogger<UpdateMedicineUnitCommandHandler> logger
        ) : ICommandHandler<UpdateMedicineUnitCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateMedicineUnitCommand command, CancellationToken cancellationToken)
        {
            var request = command.UpdateMedicineUnitRequest;

            logger.LogDebug("UpdateMedicineUnitCommandHandler is called with MedicineUnitId: {MedicineUnitId}", command.MedicineUnitId);

            var result = new ServiceOperationResult();

            if (command.MedicineUnitId <= 0)
            {
                logger.LogWarning("UpdateMedicineUnit validation failed: invalid MedicineUnitId {MedicineUnitId}", command.MedicineUnitId);
                result.AddError(Error.Validation("MedicineUnit.Id", "Medicine unit id must be greater than 0."));
                return result;
            }

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateMedicineUnit validation failed for MedicineUnitId {MedicineUnitId}: {Errors}", command.MedicineUnitId, string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineUnit.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var medicineUnit = await medicineUnitRepository.GetSingleAsync(
                options: new QueryOptions<MedicineUnit>
                {
                    AsTracking = true,
                    Predicate = u => u.Id == command.MedicineUnitId
                },
                cancellationToken: cancellationToken);

            if (medicineUnit is null)
            {
                logger.LogWarning("UpdateMedicineUnit failed: medicine unit {MedicineUnitId} not found", command.MedicineUnitId);
                result.AddError(MedicineUnitErrors.NotFound);
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await medicineUnitRepository.AnyAsync(
                predicate: u => u.Name == name && u.Id != command.MedicineUnitId,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("UpdateMedicineUnit failed: name {Name} already exists", name);
                result.AddError(MedicineUnitErrors.NameDuplicate);
                return result;
            }

            medicineUnit.Name = name;
            medicineUnit.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine unit {MedicineUnitId} updated", medicineUnit.Id);

            return result;
        }
    }
}
