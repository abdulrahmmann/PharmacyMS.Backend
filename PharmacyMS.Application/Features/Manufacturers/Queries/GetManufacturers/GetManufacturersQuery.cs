using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Manufacturers.Queries.GetManufacturers
{
    public sealed record GetManufacturersQuery : IQuery<IReadOnlyList<GetManufacturersResponse>>;
}
