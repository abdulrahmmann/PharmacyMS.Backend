using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.MedicineCategories.Commands.CreateMedicineCategory
{
    public sealed class CreateMedicineCategoryCommandHandler(
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateMedicineCategoryRequest> validator,
        ILogger<CreateMedicineCategoryCommandHandler> logger
        ) : ICommandHandler<CreateMedicineCategoryCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateMedicineCategoryCommand command, CancellationToken cancellationToken)
        {
            var request = command.CreateMedicineCategoryRequest;

            logger.LogDebug("CreateMedicineCategoryCommandHandler is called with Name: {Name}", request.Name);

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateMedicineCategory validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"MedicineCategory.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var name = request.Name.Trim();

            var existMedicineCategory = await medicineCategoryRepository.AnyAsync(t => t.Name == name, cancellationToken: cancellationToken);

            if (existMedicineCategory)
            {
                logger.LogWarning("CreateMedicineCategory failed: name {Name} already exists", name);
                result.AddError(MedicineCategoryErrors.NameDuplicate);
                return result;
            }

            var medicineCategory = new MedicineCategory
            {
                Name = name,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim()
            };

            await medicineCategoryRepository.AddAsync(medicineCategory, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Medicine category {MedicineCategoryId} ({Name}) created", medicineCategory.Id, medicineCategory.Name);

            result.Result = medicineCategory.Id;
            return result;
        }
    }
}
