using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PharmacyMS.Application.Common.DTOs;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Application.Features.Medicines.Queries.Common;
using PharmacyMS.Domain.Common.Results;
using PharmacyMS.Domain.Medicines;
using PharmacyMS.Domain.Medicines.Errors;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicineById
{
    public sealed class GetMedicineByIdQueryHandler(
        ICoreRepository<Medicine> medicineRepository,
        ILogger<GetMedicineByIdQueryHandler> logger
        ) : IQueryHandler<GetMedicineByIdQuery, GetMedicineByIdResponse>
    {
        public async Task<ServiceOperationResult<GetMedicineByIdResponse>> Handle(GetMedicineByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogDebug("GetMedicineByIdQueryHandler is called with param MedicineId: {MedicineId}", query.MedicineId);

            var result = new ServiceOperationResult<GetMedicineByIdResponse>();

            if (query.MedicineId <= 0)
            {
                logger.LogWarning("GetMedicineById validation failed: invalid MedicineId {MedicineId}", query.MedicineId);
                result.AddError(Error.Validation("Medicine.Id", "Medicine id must be greater than 0."));
                return result;
            }

            var medicine = await medicineRepository.GetSingleAsync(
                options: new QueryOptions<Medicine>
                {
                    AsTracking = false,
                    Include = m => m.Include(i => i.MedicineIngredients).Include(p => p.MedicinePackagings).ThenInclude(b => b.MedicineBarcodes),
                    Predicate = m => m.Id == query.MedicineId
                },
                selector: MedicineSelector,
                cancellationToken: cancellationToken
            );

            if (medicine is null)
            {
                logger.LogWarning("GetMedicineById failed: medicine {MedicineId} not found", query.MedicineId);
                result.AddError(MedicineErrors.NotFound);
                return result;
            }

            logger.LogInformation("Medicine {MedicineId} returned with {PackagingsCount} packagings and {IngredientsCount} ingredients",
                medicine.Id, medicine.Packagings.Count, medicine.Ingredients.Count);

            result.Result = medicine;
            return result;
        }

        #region Private Methods
        private static readonly Expression<Func<Medicine, GetMedicineByIdResponse>> MedicineSelector =
            medicine => new GetMedicineByIdResponse
            {
                Id = medicine.Id,
                Name = medicine.Name,
                ScientificName = medicine.ScientificName,
                Description = medicine.Description,
                Sku = medicine.Sku,
                ImageUrl = medicine.ImageUrl,
                RequiresPrescription = medicine.RequiresPrescription,

                MedicineCategoryId = medicine.MedicineCategoryId,
                MedicineCategoryName = medicine.MedicineCategory.Name,
                MedicineTypeId = medicine.MedicineTypeId,
                MedicineTypeName = medicine.MedicineType.Name,
                MedicineBrandId = medicine.MedicineBrandId,
                MedicineBrandName = medicine.MedicineBrand.Name,
                DosageFormId = medicine.DosageFormId,
                DosageFormName = medicine.DosageForm.Name,
                ManufacturerId = medicine.ManufacturerId,
                ManufacturerName = medicine.Manufacturer.Name,
                BaseUnitId = medicine.BaseUnitId,
                BaseUnitName = medicine.BaseUnit.Name,

                Audit = new AuditDto
                {
                    CreatedOn = medicine.CreatedOn,
                    CreatedBy = medicine.CreatedBy,
                    ModifiedOn = medicine.ModifiedOn,
                    ModifiedBy = medicine.ModifiedBy,
                    ActivationOn = medicine.ActivationOn,
                    ActivationBy = medicine.ActivationBy
                },

                Packagings = medicine.MedicinePackagings
                    .OrderBy(p => p.QuantityInBaseUnit)
                    .Select(p => new MedicinePackagingDto
                    {
                        Id = p.Id,
                        MedicineUnitId = p.MedicineUnitId,
                        MedicineUnitName = p.MedicineUnit.Name,
                        QuantityInBaseUnit = p.QuantityInBaseUnit,
                        SellingPrice = p.SellingPrice,
                        IsDefaultSaleUnit = p.IsDefaultSaleUnit,
                        IsDefaultPurchaseUnit = p.IsDefaultPurchaseUnit,
                        IsUsedInSales = p.SaleItems.Any(),
                        Barcodes = p.MedicineBarcodes
                        .OrderBy(b => b.Barcode)
                        .Select(b => new MedicineBarcodeDto
                        {
                            Id = b.Id,
                            Barcode = b.Barcode
                        }).ToList()
                    }).ToList(),

                Ingredients = medicine.MedicineIngredients
                    .OrderBy(i => i.Ingredient.Name)
                    .Select(i => new MedicineIngredientDto
                    {
                        Id = i.Id,
                        IngredientId = i.IngredientId,
                        IngredientName = i.Ingredient.Name,
                        Strength = i.Strength,
                        StrengthUnit = i.StrengthUnit
                    })
                    .ToList()
            };
        #endregion
    }
}