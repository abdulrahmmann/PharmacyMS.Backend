using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineCategories.Queries.GetMedicineCategories
{
    public sealed record GetMedicineCategoriesQuery : IQuery<IReadOnlyList<GetMedicineCategoriesResponse>>;
}
