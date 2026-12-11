using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Commands.BulkDeleteUsers
{
    public sealed record BulkDeleteUsersCommand(BulkUserIdsRequest BulkUserIdsRequest) : IBulkCommand;
}
