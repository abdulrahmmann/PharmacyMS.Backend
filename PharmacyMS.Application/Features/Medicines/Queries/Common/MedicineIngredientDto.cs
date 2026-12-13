namespace PharmacyMS.Application.Features.Medicines.Queries.Common
{
    public sealed record MedicineIngredientDto
    {
        public int Id { get; init; }
        public int IngredientId { get; init; }
        public string IngredientName { get; init; } = null!;
        public string IngredientDescription { get; init; } = null!;
        public decimal Strength { get; init; }
        public string StrengthUnit { get; init; } = null!;
    }
}
