namespace PharmacyMS.Application.Features.DosageForms.Commands.UpdateDosageForm
{
    public sealed record UpdateDosageFormRequest(
        string Name,
        string? Description
    );
}
