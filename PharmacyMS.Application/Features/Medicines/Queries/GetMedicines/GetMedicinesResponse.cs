namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicines
{
    public sealed record GetMedicinesResponse(
        int Id,
        string Name,
        string Description,
        string ScientificName,
        string Sku,
        string ImageUrl,
        bool RequiresPrescription,
        bool IsActive,
        int MedicineCategoryId,
        string MedicineCategoryName,
        int MedicineTypeId,
        string MedicineTypeName,
        int MedicineBrandId,
        string MedicineBrandName,
        int DosageFormId,
        string DosageFormName,
        int ManufacturerId,
        string ManufacturerName,
        string BaseUnitName,
        decimal? DefaultSellingPrice,
        string? DefaultSaleUnitName
    );
}