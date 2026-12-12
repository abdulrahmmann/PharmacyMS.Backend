namespace PharmacyMS.Application.Features.DosageForms.Queries.GetDosageForms
{
    public sealed record GetDosageFormsResponse(
        int Id,
        string Name,
        string? Description,
        int MedicinesCount
    );
}
