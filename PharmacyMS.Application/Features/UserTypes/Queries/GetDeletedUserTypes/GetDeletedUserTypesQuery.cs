using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.UserTypes.Queries.GetDeletedUserTypes
{
    public sealed record GetDeletedUserTypesQuery : IQuery<IReadOnlyList<GetDeletedUserTypesResponse>>;
}
