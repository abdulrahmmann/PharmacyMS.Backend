using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.MedicineBrands.Queries.GetMedicineBrands
{
    public sealed record GetMedicineBrandsQuery : IQuery<IReadOnlyList<GetMedicineBrandsResponse>>;
}
