using MessagePack;

namespace PharmacyMS.Application.Features.Medicines.Common
{
    [MessagePackObject]
    public sealed record MedicineResponse(
        [property: Key(0)] int Id,
        [property: Key(1)] string Name,
        [property: Key(2)] string ScientificName,
        [property: Key(3)] string? Description,
        [property: Key(4)] string Sku,
        [property: Key(5)] bool RequiresPrescription,
        [property: Key(6)] string? ImageUrl,
        [property: Key(7)] int MedicineCategoryId,
        [property: Key(8)] string MedicineCategoryName,
        [property: Key(9)] int MedicineTypeId,
        [property: Key(10)] string MedicineTypeName,
        [property: Key(11)] int? MedicineBrandId,
        [property: Key(12)] string? MedicineBrandName,
        [property: Key(13)] int BaseUnitId,
        [property: Key(14)] string BaseUnitName,
        [property: Key(15)] int DosageFormId,
        [property: Key(16)] string DosageFormName,
        [property: Key(17)] int ManufacturerId,
        [property: Key(18)] string ManufacturerName
    );
}