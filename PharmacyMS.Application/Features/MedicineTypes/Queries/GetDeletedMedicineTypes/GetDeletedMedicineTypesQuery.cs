using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineTypes.Queries.GetDeletedMedicineTypes
{
    public sealed record GetDeletedMedicineTypesQuery : IQuery<IReadOnlyList<GetDeletedMedicineTypesResponse>>;
}
