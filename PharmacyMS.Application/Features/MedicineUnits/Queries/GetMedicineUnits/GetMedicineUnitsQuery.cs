using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineUnits.Queries.GetMedicineUnits
{
    public sealed record GetMedicineUnitsQuery : IQuery<IReadOnlyList<GetMedicineUnitsResponse>>;
}
