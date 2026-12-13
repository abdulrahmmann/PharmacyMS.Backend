namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicinesLookup
{
    public sealed record GetMedicinesLookupResponse
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string Sku { get; init; } = null!;
    }
}
