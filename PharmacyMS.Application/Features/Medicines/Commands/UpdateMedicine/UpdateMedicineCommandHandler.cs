using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.Caching;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Medicines.Commands.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Entities;
using PharmacyMS.Domain.Medicines.Errors;
using PharmacyMS.Domain.Sales.Entities;

namespace PharmacyMS.Application.Features.Medicines.Commands.UpdateMedicine
{
    public sealed class UpdateMedicineCommandHandler(
        ICoreRepository<Medicine> medicineRepository,
        ICoreRepository<MedicineCategory> medicineCategoryRepository,
        ICoreRepository<MedicineType> medicineTypeRepository,
        ICoreRepository<MedicineBrand> medicineBrandRepository,
        ICoreRepository<DosageForm> dosageFormRepository,
        ICoreRepository<Manufacturer> manufacturerRepository,
        ICoreRepository<MedicineUnit> medicineUnitRepository,
        ICoreRepository<Ingredient> ingredientRepository,
        ICoreRepository<MedicinePackaging> medicinePackagingRepository,
        ICoreRepository<MedicineBarcode> medicineBarcodeRepository,
        ICoreRepository<MedicineIngredient> medicineIngredientRepository,
        ICoreRepository<SaleItem> saleItemRepository,
        IMedicineCacheService medicineCacheService,
        IUnitOfWork unitOfWork,
        IValidator<UpdateMedicineRequest> validator,
        ILogger<UpdateMedicineCommandHandler> logger
        ) : ICommandHandler<UpdateMedicineCommand>
    {
        public async Task<ServiceOperationResult> Handle(UpdateMedicineCommand command, CancellationToken cancellationToken)
        {
            var request = command.MedicineRequest;

            logger.LogDebug("UpdateMedicineCommandHandler is called for MedicineId: {MedicineId} with {@Request}", command.MedicineId, request);

            var result = new ServiceOperationResult();

            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                logger.LogWarning("UpdateMedicine validation failed: {Errors}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                result.AddErrors(validationResult.Errors.Select(e => Error.Validation($"Medicine.{e.PropertyName}", e.ErrorMessage)));
                return result;
            }

            var medicine = await medicineRepository.GetSingleAsync(
                options: new QueryOptions<Medicine>
                {
                    AsTracking = true,
                    Predicate = m => m.Id == command.MedicineId,
                    Include = q => q
                        .Include(m => m.MedicinePackagings).ThenInclude(p => p.MedicineBarcodes)
                        .Include(m => m.MedicineIngredients)
                },
                cancellationToken: cancellationToken);

            if (medicine is null)
            {
                logger.LogWarning("UpdateMedicine failed: medicine {MedicineId} not found", command.MedicineId);
                result.AddError(MedicineErrors.NotFound);
                return result;
            }

            var currentPackagingIds = medicine.MedicinePackagings.Select(p => p.Id).ToHashSet();

            var hasUnknownPackaging = request.MedicinePackagings.Any(p => p.Id.HasValue && !currentPackagingIds.Contains(p.Id.Value));

            if (hasUnknownPackaging)
            {
                logger.LogWarning("UpdateMedicine failed: request has packagings that don't belong to medicine {MedicineId}", medicine.Id);
                result.AddError(MedicinePackagingErrors.NotFound);
                return result;
            }

            var referenceErrors = await ValidateReferencesAsync(medicine, request, cancellationToken);

            if (referenceErrors.Count > 0)
            {
                logger.LogWarning("UpdateMedicine failed: {Errors}", string.Join(", ", referenceErrors.Select(e => e.Code)));
                result.AddErrors(referenceErrors);
                return result;
            }

            medicine.Name = request.Name.Trim();
            medicine.ScientificName = request.ScientificName.Trim();
            medicine.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            medicine.Sku = request.Sku.Trim();
            medicine.RequiresPrescription = request.RequiresPrescription;
            medicine.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
            medicine.MedicineCategoryId = request.MedicineCategoryId;
            medicine.MedicineTypeId = request.MedicineTypeId;
            medicine.MedicineBrandId = request.MedicineBrandId;
            medicine.BaseUnitId = request.BaseUnitId;
            medicine.DosageFormId = request.DosageFormId;
            medicine.ManufacturerId = request.ManufacturerId;

            SyncPackagings(medicine, request.MedicinePackagings);
            SyncIngredients(medicine, request.MedicineIngredients);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await medicineCacheService.RemoveLookupAsync(cancellationToken);

            logger.LogInformation("Medicine {MedicineId} ({Name}) updated", medicine.Id, medicine.Name);

            return result;
        }

        #region Private Methods
        private async Task<List<Error>> ValidateReferencesAsync(Medicine medicine, UpdateMedicineRequest request, CancellationToken cancellationToken)
        {
            var errors = new List<Error>();

            var name = request.Name.Trim();

            var nameChanged = !string.Equals(medicine.Name, name, StringComparison.Ordinal);

            if (nameChanged)
            {
                var nameExists = await medicineRepository.AnyAsync(
                    predicate: m => m.Name == name && m.Id != medicine.Id, cancellationToken: cancellationToken);
                if (nameExists)
                    errors.Add(MedicineErrors.NameDuplicate);
            }

            var sku = request.Sku.Trim();

            var skuChanged = !string.Equals(medicine.Sku, sku, StringComparison.Ordinal);

            if (skuChanged)
            {
                var skuExists = await medicineRepository.AnyAsync(
                    predicate: m => m.Sku == sku && m.Id != medicine.Id, cancellationToken: cancellationToken);
                if (skuExists)
                    errors.Add(MedicineErrors.SkuDuplicate);
            }

            if (medicine.MedicineCategoryId != request.MedicineCategoryId)
            {
                var categoryExists = await medicineCategoryRepository.AnyAsync(
                    predicate: c => c.Id == request.MedicineCategoryId, cancellationToken: cancellationToken);
                if (!categoryExists)
                    errors.Add(MedicineErrors.LookupNotFound("MedicineCategory"));
            }

            if (medicine.MedicineTypeId != request.MedicineTypeId)
            {
                var typeExists = await medicineTypeRepository.AnyAsync(
                    predicate: t => t.Id == request.MedicineTypeId, cancellationToken: cancellationToken);
                if (!typeExists)
                    errors.Add(MedicineErrors.LookupNotFound("MedicineType"));
            }

            if (medicine.MedicineBrandId != request.MedicineBrandId)
            {
                var brandExists = await medicineBrandRepository.AnyAsync(
                    predicate: b => b.Id == request.MedicineBrandId, cancellationToken: cancellationToken);
                if (!brandExists)
                    errors.Add(MedicineErrors.LookupNotFound("MedicineBrand"));
            }

            if (medicine.DosageFormId != request.DosageFormId)
            {
                var dosageFormExists = await dosageFormRepository.AnyAsync(
                    predicate: d => d.Id == request.DosageFormId, cancellationToken: cancellationToken);
                if (!dosageFormExists)
                    errors.Add(MedicineErrors.LookupNotFound("DosageForm"));
            }

            if (medicine.ManufacturerId != request.ManufacturerId)
            {
                var manufacturerExists = await manufacturerRepository.AnyAsync(
                    predicate: m => m.Id == request.ManufacturerId, cancellationToken: cancellationToken);
                if (!manufacturerExists)
                    errors.Add(MedicineErrors.LookupNotFound("Manufacturer"));
            }

            if (medicine.BaseUnitId != request.BaseUnitId)
            {
                var baseUnitExists = await medicineUnitRepository.AnyAsync(
                    predicate: u => u.Id == request.BaseUnitId, cancellationToken: cancellationToken);
                if (!baseUnitExists)
                    errors.Add(MedicineErrors.BaseUnitNotFound);
            }

            var packagingUnitIds = request.MedicinePackagings
                .Select(p => p.MedicineUnitId)
                .ToHashSet();

            var existingPackagingUnitIds = await medicineUnitRepository.GetListAsync(
                selector: u => u.Id,
                options: new QueryOptions<MedicineUnit>
                {
                    Predicate = u => packagingUnitIds.Contains(u.Id)
                },
                cancellationToken: cancellationToken);

            var missingPackagingUnit = existingPackagingUnitIds.Count != packagingUnitIds.Count;
            if (missingPackagingUnit)
                errors.Add(MedicineErrors.LookupNotFound("PackagingUnit"));

            var requestPackagingIds = request.MedicinePackagings
                .Where(p => p.Id.HasValue)
                .Select(p => p.Id!.Value)
                .ToHashSet();

            var removedPackagingIds = medicine.MedicinePackagings
                .Where(p => !requestPackagingIds.Contains(p.Id))
                .Select(p => p.Id)
                .ToList();

            if (removedPackagingIds.Count > 0)
            {
                var packagingInUse = await saleItemRepository.AnyAsync(
                    predicate: s => removedPackagingIds.Contains(s.MedicinePackagingId), cancellationToken: cancellationToken);
                if (packagingInUse)
                    errors.Add(MedicinePackagingErrors.InUse);
            }

            var ingredientIds = request.MedicineIngredients
                .Select(i => i.IngredientId)
                .ToHashSet();

            if (ingredientIds.Count > 0)
            {
                var existingIngredientIds = await ingredientRepository.GetListAsync(
                    selector: i => i.Id,
                    options: new QueryOptions<Ingredient>
                    {
                        Predicate = i => ingredientIds.Contains(i.Id)
                    },
                    cancellationToken: cancellationToken);

                var missingIngredient = existingIngredientIds.Count != ingredientIds.Count;
                if (missingIngredient)
                    errors.Add(MedicineErrors.LookupNotFound("Ingredient"));
            }

            var barcodes = request.MedicinePackagings
                .SelectMany(p => NormalizeBarcodes(p.Barcodes))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (barcodes.Count > 0)
            {
                var barcodeUsedByOtherMedicine = await medicineBarcodeRepository.AnyAsync(
                    predicate: b => barcodes.Contains(b.Barcode) && b.MedicinePackaging.MedicineId != medicine.Id,
                    cancellationToken: cancellationToken);
                if (barcodeUsedByOtherMedicine)
                    errors.Add(MedicineBarcodeErrors.BarcodeDuplicate);
            }

            return errors;
        }

        private void SyncPackagings(Medicine medicine, IReadOnlyCollection<MedicinePackagingRequest> packagings)
        {
            var requestPackagingIds = packagings
                .Where(p => p.Id.HasValue)
                .Select(p => p.Id!.Value)
                .ToHashSet();

            var removedPackagings = medicine.MedicinePackagings
                .Where(p => !requestPackagingIds.Contains(p.Id))
                .ToList();

            medicinePackagingRepository.RemoveRange(removedPackagings);

            foreach (var packagingRequest in packagings)
            {
                var barcodes = NormalizeBarcodes(packagingRequest.Barcodes);

                if (packagingRequest.Id is null)
                {
                    medicine.MedicinePackagings.Add(new MedicinePackaging
                    {
                        MedicineUnitId = packagingRequest.MedicineUnitId,
                        QuantityInBaseUnit = packagingRequest.QuantityInBaseUnit,
                        SellingPrice = packagingRequest.SellingPrice,
                        IsDefaultSaleUnit = packagingRequest.IsDefaultSaleUnit,
                        IsDefaultPurchaseUnit = packagingRequest.IsDefaultPurchaseUnit,
                        MedicineBarcodes = barcodes.Select(b => new MedicineBarcode { Barcode = b }).ToList()
                    });
                    continue;
                }

                var packaging = medicine.MedicinePackagings.First(p => p.Id == packagingRequest.Id);

                packaging.MedicineUnitId = packagingRequest.MedicineUnitId;
                packaging.QuantityInBaseUnit = packagingRequest.QuantityInBaseUnit;
                packaging.SellingPrice = packagingRequest.SellingPrice;
                packaging.IsDefaultSaleUnit = packagingRequest.IsDefaultSaleUnit;
                packaging.IsDefaultPurchaseUnit = packagingRequest.IsDefaultPurchaseUnit;

                SyncBarcodes(packaging, barcodes);
            }
        }

        private void SyncBarcodes(MedicinePackaging packaging, HashSet<string> barcodes)
        {
            var removedBarcodes = packaging.MedicineBarcodes
                .Where(b => !barcodes.Contains(b.Barcode))
                .ToList();

            medicineBarcodeRepository.RemoveRange(removedBarcodes);

            var currentBarcodes = packaging.MedicineBarcodes
                .Select(b => b.Barcode)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var barcode in barcodes.Where(b => !currentBarcodes.Contains(b)))
                packaging.MedicineBarcodes.Add(new MedicineBarcode { Barcode = barcode });
        }

        private void SyncIngredients(Medicine medicine, IReadOnlyCollection<MedicineIngredientRequest> ingredients)
        {
            var requestIngredientIds = ingredients
                .Select(i => i.IngredientId)
                .ToHashSet();

            var removedIngredients = medicine.MedicineIngredients
                .Where(i => !requestIngredientIds.Contains(i.IngredientId))
                .ToList();

            medicineIngredientRepository.RemoveRange(removedIngredients);

            foreach (var ingredientRequest in ingredients)
            {
                var ingredient = medicine.MedicineIngredients
                    .FirstOrDefault(i => i.IngredientId == ingredientRequest.IngredientId);

                if (ingredient is null)
                {
                    medicine.MedicineIngredients.Add(new MedicineIngredient
                    {
                        IngredientId = ingredientRequest.IngredientId,
                        Strength = ingredientRequest.Strength,
                        StrengthUnit = ingredientRequest.StrengthUnit.Trim()
                    });
                    continue;
                }

                ingredient.Strength = ingredientRequest.Strength;
                ingredient.StrengthUnit = ingredientRequest.StrengthUnit.Trim();
            }
        }

        private static HashSet<string> NormalizeBarcodes(IReadOnlyList<string>? barcodes) =>
            (barcodes ?? [])
                .Where(b => !string.IsNullOrWhiteSpace(b))
                .Select(b => b.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        #endregion
    }
}