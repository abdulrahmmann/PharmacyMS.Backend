namespace PharmacyMS.Application.Features.MedicineTypes.Commands.UpdateMedicineType
{
    public sealed record UpdateMedicineTypeRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
