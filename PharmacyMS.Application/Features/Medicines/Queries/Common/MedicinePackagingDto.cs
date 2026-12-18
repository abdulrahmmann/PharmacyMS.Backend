namespace PharmacyMS.Application.Features.Medicines.Queries.Common
{
    public sealed record MedicinePackagingDto
    {
        public int Id { get; init; }
        public int MedicineUnitId { get; init; }
        public string MedicineUnitName { get; init; } = null!;
        public int QuantityInBaseUnit { get; init; }
        public decimal SellingPrice { get; init; }
        public bool IsDefaultSaleUnit { get; init; }
        public bool IsDefaultPurchaseUnit { get; init; }
        public bool IsUsedInSales { get; init; }
        public IReadOnlyList<MedicineBarcodeDto> Barcodes { get; init; } = [];
    }
}
