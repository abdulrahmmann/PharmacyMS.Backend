namespace PharmacyMS.Application.Features.MedicineUnits.Queries.GetMedicineUnits
{
    public sealed record GetMedicineUnitsResponse(
        int Id,
        string Name,
        string? Description,
        int MedicinesCount,
        int PackagingsCount
    );
}
