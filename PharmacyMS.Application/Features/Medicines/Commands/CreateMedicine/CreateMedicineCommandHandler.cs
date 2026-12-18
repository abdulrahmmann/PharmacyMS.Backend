using FluentValidation;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;

namespace PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine
{
    public sealed class CreateMedicineCommandHandler(
        ICoreRepository<Medicine> medicineRepository,
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ICoreRepository<MedicineType> medicineTypeRepository,
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ICoreRepository<DosageForm> dosageFormRepository,
        ICoreRepository<Manufacturer> manufacturerRepository,
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        ICoreRepository<Ingredient> ingredientRepository,
        ICoreRepository<MedicineBarcode> medicineBarcodeRepository,
        IMedicineCacheService medicineCacheService,
        ICurrentUserService currentUserService,
        IUnitOfWork unitOfWork,
        IValidator<CreateMedicineRequest> validator,
        ILogger<CreateMedicineCommandHandler> logger
        ) : ICommandHandler<CreateMedicineCommand, int>
    {
        public async Task<ServiceOperationResult<int>> Handle(CreateMedicineCommand command, CancellationToken cancellationToken)
        {
            logger.LogDebug("CreateMedicineCommandHandler is called with params: {@Request}", command.MedicineRequest);

            var request = command.MedicineRequest;

            var result = new ServiceOperationResult<int>();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("CreateMedicine validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Medicine.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var lookupErrors = await ValidateLookupsAsync(request, cancellationToken);

            if (lookupErrors.Count > 0)
            {
                logger.LogWarning("CreateMedicine failed: {Errors}", string.Join(", ", lookupErrors.Select(e => e.Code)));
                result.AddErrors(lookupErrors);
                return result;
            }

            var medicine = new Medicine
            {
                Name = request.Name.Trim(),
                ScientificName = request.ScientificName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                Sku = request.Sku.Trim(),
                RequiresPrescription = request.RequiresPrescription,
                ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
                MedicineCategoryId = request.MedicineCategoryId,
                MedicineTypeId = request.MedicineTypeId,
                MedicineBrandId = request.MedicineBrandId,
                BaseUnitId = request.BaseUnitId,
                DosageFormId = request.DosageFormId,
                ManufacturerId = request.ManufacturerId,
                ActivationOn = DateTimeOffset.UtcNow,
                ActivationBy = currentUserService.UserName,
                MedicinePackagings = request.MedicinePackagings.Select(p => new MedicinePackaging
                {
                    MedicineUnitId = p.MedicineUnitId,
                    QuantityInBaseUnit = p.QuantityInBaseUnit,
                    SellingPrice = p.SellingPrice,
                    IsDefaultSaleUnit = p.IsDefaultSaleUnit,
                    IsDefaultPurchaseUnit = p.IsDefaultPurchaseUnit,
                    MedicineBarcodes = (p.Barcodes ?? [])
                        .Where(b => !string.IsNullOrWhiteSpace(b))
                        .Select(b => new MedicineBarcode { Barcode = b.Trim() }).ToList()
                }).ToList(),
                MedicineIngredients = request.MedicineIngredients.Select(i => new MedicineIngredient
                {
                    IngredientId = i.IngredientId,
                    Strength = i.Strength,
                    StrengthUnit = i.StrengthUnit.Trim()
                }).ToList()
            };

            await medicineRepository.AddAsync(medicine);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            await medicineCacheService.RemoveLookupAsync();

            logger.LogInformation("Medicine created successfully with Id: {MedicineId}, Name: {Name}, Packagings Count: {PackagingsCount}, Ingredients Count: {IngredientsCount}",
               medicine.Id, medicine.Name, medicine.MedicinePackagings.Count, medicine.MedicineIngredients.Count);

            result.Result = medicine.Id;

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateLookupsAsync(CreateMedicineRequest request, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            var nameExists = await medicineRepository.AnyAsync(
               predicate: m => m.Name == request.Name.Trim(), cancellationToken: cancellationToken);

            if (nameExists)
                errors.Add(MedicineErrors.NameDuplicate);

            var skuExists = await medicineRepository.AnyAsync(
                predicate: m => m.Sku == request.Sku.Trim(), cancellationToken: cancellationToken);

            if (skuExists)
                errors.Add(MedicineErrors.SkuDuplicate);

            var categoryExists = await medicineCategoryRepository.AnyAsync(
                predicate: c => c.Id == request.MedicineCategoryId, cancellationToken: cancellationToken);
            if (!categoryExists)
                errors.Add(MedicineErrors.LookupNotFound("MedicineCategory"));

            var typeExists = await medicineTypeRepository.AnyAsync(
                predicate: t => t.Id == request.MedicineTypeId, cancellationToken: cancellationToken);
            if (!typeExists)
                errors.Add(MedicineErrors.LookupNotFound("MedicineType"));

            var brandExists = await medicineBrandRepository.AnyAsync(
                predicate: b => b.Id == request.MedicineBrandId, cancellationToken: cancellationToken);
            if (!brandExists)
                errors.Add(MedicineErrors.LookupNotFound("MedicineBrand"));

            var dosageFormExists = await dosageFormRepository.AnyAsync(
                predicate: d => d.Id == request.DosageFormId, cancellationToken: cancellationToken);
            if (!dosageFormExists)
                errors.Add(MedicineErrors.LookupNotFound("DosageForm"));

            var manufacturerExists = await manufacturerRepository.AnyAsync(
                predicate: m => m.Id == request.ManufacturerId, cancellationToken: cancellationToken);
            if (!manufacturerExists)
                errors.Add(MedicineErrors.LookupNotFound("Manufacturer"));

            var baseUnitExists = await medicineUnitRepository.AnyAsync(
                predicate: u => u.Id == request.BaseUnitId, cancellationToken: cancellationToken);
            if (!baseUnitExists)
                errors.Add(MedicineErrors.BaseUnitNotFound);

            // Package Units Validation.
            var packageUnitIds = request.MedicinePackagings.Select(p => p.MedicineUnitId).ToHashSet();

            if (packageUnitIds.Count <= 0) return errors;

            var existingPackagingUnitIds = await medicineUnitRepository.GetListAsync(
                selector: p => p.Id,
                options: new QueryOptions<MedicineUnit>
                {
                    Predicate = p => packageUnitIds.Contains(p.Id)
                },
                cancellationToken: cancellationToken
            );

            if (existingPackagingUnitIds.Count != packageUnitIds.Count)
                errors.Add(MedicineErrors.LookupNotFound("PackagingUnit"));

            // Barcodes Validation.
            var barcodes = request.MedicinePackagings.SelectMany(p => p.Barcodes ?? [])
                .Where(b => !string.IsNullOrWhiteSpace(b)).Select(b => b.Trim()).ToHashSet();

            if (barcodes.Count > 0)
            {
                var barcodeExists = await medicineBarcodeRepository.AnyAsync(
                    predicate: b => barcodes.Contains(b.Barcode), cancellationToken: cancellationToken);

                if (barcodeExists)
                    errors.Add(MedicineBarcodeErrors.BarcodeDuplicate);
            }

            // Ingredients Validation.
            var ingredientIds = request.MedicineIngredients.Select(i => i.IngredientId).ToHashSet();

            if (ingredientIds.Count <= 0) return errors;

            var existingIngredientIds = await ingredientRepository.GetListAsync(
                selector: i => i.Id,
                options: new QueryOptions<Ingredient>
                {
                    Predicate = i => ingredientIds.Contains(i.Id)
                },
                cancellationToken: cancellationToken
            );

            if (ingredientIds.Count != existingIngredientIds.Count)
                errors.Add(MedicineErrors.LookupNotFound("Ingredient"));

            return errors;
        }
        #endregion
    }
}