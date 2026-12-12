using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineTypes.Queries.GetMedicineTypes
{
    public sealed record GetMedicineTypesQuery : IQuery<IReadOnlyList<GetMedicineTypesResponse>>;
}
