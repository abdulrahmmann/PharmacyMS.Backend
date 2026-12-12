using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineUnits.Queries.GetDeletedMedicineUnits
{
    public sealed record GetDeletedMedicineUnitsQuery : IQuery<IReadOnlyList<GetDeletedMedicineUnitsResponse>>;
}
