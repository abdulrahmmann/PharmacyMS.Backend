using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Users.Queries.GetUserById
{
    public sealed record GetUserByIdQuery(int UserId) : IQuery<GetUserByIdResponse>;
}
