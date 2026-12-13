using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicineById
{
    public sealed record GetMedicineByIdQuery(int MedicineId) : IQuery<GetMedicineByIdResponse>;
}
