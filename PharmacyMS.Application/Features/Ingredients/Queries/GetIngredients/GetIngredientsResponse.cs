namespace PharmacyMS.Application.Features.Ingredients.Queries.GetIngredients
{
    public sealed record GetIngredientsResponse(
        int Id,
        string Name,
        string? Description,
        int MedicinesCount
    );
}
