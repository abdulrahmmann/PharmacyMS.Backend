namespace PharmacyMS.Application.Features.Medicines.Queries.GetDeletedMedicines
{
    public sealed record GetDeletedMedicinesResponse
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string ScientificName { get; init; } = null!;
        public string Sku { get; init; } = null!;
        public string ImageUrl { get; init; } = null!;
        public string MedicineCategoryName { get; init; } = null!;
        public string MedicineBrandName { get; init; } = null!;
        public string ManufacturerName { get; init; } = null!;
        public DateTimeOffset? DeletedOn { get; init; }
        public string? DeletedBy { get; init; }
    }
}
