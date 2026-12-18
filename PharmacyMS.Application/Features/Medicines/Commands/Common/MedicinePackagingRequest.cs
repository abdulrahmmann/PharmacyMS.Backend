namespace PharmacyMS.Application.Features.Medicines.Commands.Common
{
    public sealed record MedicinePackagingRequest(
        int QuantityInBaseUnit,
        decimal SellingPrice,
        bool IsDefaultSaleUnit,
        bool IsDefaultPurchaseUnit,
        int MedicineUnitId,
        IReadOnlyList<string>? Barcodes
    );
}