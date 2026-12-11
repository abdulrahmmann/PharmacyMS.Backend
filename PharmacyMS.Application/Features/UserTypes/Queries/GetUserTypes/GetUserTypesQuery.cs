using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.UserTypes.Common;

namespace PharmacyMS.Application.Features.UserTypes.Queries.GetUserTypes
{
    public sealed record GetUserTypesQuery : IQuery<IReadOnlyList<UserTypeResponse>>;
}
