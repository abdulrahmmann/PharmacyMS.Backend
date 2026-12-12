using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.DosageForms.Commands.CreateDosageForm
{
    public sealed class CreateDosageFormCommandHandler(
        ICoreRepository<DosageForm> dosageFormRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateDosageFormRequest> validator,
        ILogger<CreateDosageFormCommandHandler> logger
        ) : ICommandHandler<CreateDosageFormCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateDosageFormCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateDosageFormRequest;

            logger.LogDebug("CreateDosageFormCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateDosageForm validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"DosageForm.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var nameExists = await dosageFormRepository.AnyAsync(
                predicate: d => d.Name == name,
                cancellationToken: cancellationToken);

            if (nameExists)
            {
                logger.LogWarning("CreateDosageForm failed: name {Name} already exists", name);
                result.AddError(DosageFormErrors.NameDuplicate);
                return result;
            }

            var dosageForm = new DosageForm
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
            };

            await dosageFormRepository.AddAsync(dosageForm, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Dosage form {DosageFormId} ({Name}) created", dosageForm.Id, dosageForm.Name);

            result.Result = dosageForm.Id;
            return result;
        }
    }
}
