using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineBrands.Queries.GetDeletedMedicineBrands
{
    public sealed record GetDeletedMedicineBrandsQuery : IQuery<IReadOnlyList<GetDeletedMedicineBrandsResponse>>;
}
