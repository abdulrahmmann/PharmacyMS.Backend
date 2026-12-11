using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Queries.GetUserById
{
    public sealed record GetUserByIdQuery(int UserId) : IQuery<UserDetailsResponse>;
}
