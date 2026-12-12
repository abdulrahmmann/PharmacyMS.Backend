using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineCategories.Queries.GetDeletedMedicineCategories
{
    public sealed record GetDeletedMedicineCategoriesQuery : IQuery<IReadOnlyList<GetDeletedMedicineCategoriesResponse>>;
}
