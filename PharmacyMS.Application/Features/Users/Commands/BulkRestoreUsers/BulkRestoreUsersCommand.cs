using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Commands.BulkRestoreUsers
{
    public sealed record BulkRestoreUsersCommand(BulkUserIdsRequest BulkUserIdsRequest) : IBulkCommand;
}
