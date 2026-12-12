namespace PharmacyMS.Application.Features.MedicineUnits.Commands.CreateMedicineUnit
{
    public sealed record CreateMedicineUnitRequest(
        string Name,
        string? Description
    );
}
