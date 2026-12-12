using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Features.Manufacturers.Queries.GetManufacturers
{
    public sealed record GetManufacturersResponse(
        int Id,
        string Name,
        string? Description,
        Address? Address,
        ContactInfo ContactInfo,
        int MedicinesCount
    );
}
