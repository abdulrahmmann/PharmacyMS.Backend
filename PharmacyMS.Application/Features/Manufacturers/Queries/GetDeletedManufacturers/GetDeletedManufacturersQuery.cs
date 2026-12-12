using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Manufacturers.Queries.GetDeletedManufacturers
{
    public sealed record GetDeletedManufacturersQuery : IQuery<IReadOnlyList<GetDeletedManufacturersResponse>>;
}
