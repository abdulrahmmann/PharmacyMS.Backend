namespace PharmacyMS.Application.Features.MedicineTypes.Queries.GetMedicineTypes
{
    public sealed record GetMedicineTypesResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        int MedicinesCount
    );
}