namespace PharmacyMS.Application.Features.Medicines.Commands.Common
{
    public sealed record MedicineIngredientRequest(
        int IngredientId,
        decimal Strength,
        string StrengthUnit
    );
}