namespace PharmacyMS.Application.Features.DosageForms.Commands.CreateDosageForm
{
    public sealed record CreateDosageFormRequest(
        string Name,
        string? Description
    );
}
