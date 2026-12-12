namespace PharmacyMS.Application.Features.MedicineCategories.Queries.GetMedicineCategories
{
    public sealed record GetMedicineCategoriesResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        int MedicinesCount
    );
}