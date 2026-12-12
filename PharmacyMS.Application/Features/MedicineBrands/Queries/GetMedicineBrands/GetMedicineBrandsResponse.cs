namespace PharmacyMS.Application.Features.MedicineBrands.Queries.GetMedicineBrands
{
    public sealed record GetMedicineBrandsResponse(
        int Id,
        string Name,
        string? Description,
        string? ImageUrl,
        int MedicinesCount
    );
}