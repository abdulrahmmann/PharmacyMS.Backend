namespace PharmacyMS.Application.Features.Medicines.Queries.Common
{
    public sealed record MedicineBarcodeDto
    {
        public int Id { get; init; }
        public string Barcode { get; init; } = null!;
    }
}
