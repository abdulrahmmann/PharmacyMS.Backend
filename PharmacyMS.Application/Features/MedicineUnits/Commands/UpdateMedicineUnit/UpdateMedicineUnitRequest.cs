namespace PharmacyMS.Application.Features.MedicineUnits.Commands.UpdateMedicineUnit
{
    public sealed record UpdateMedicineUnitRequest(
        string Name,
        string? Description
    );
}
