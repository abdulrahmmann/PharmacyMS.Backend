using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Queries.GetCurrentUser
{
    public sealed record GetCurrentUserQuery : IQuery<UserDetailsResponse>;
}
