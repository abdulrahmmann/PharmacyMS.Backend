namespace PharmacyMS.Application.Features.MedicineTypes.Commands.CreateMedicineType
{
    public sealed record CreateMedicineTypeRequest(
        string Name,
        string? Description,
        string? ImageUrl
    );
}
