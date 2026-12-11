using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Commands.BulkChangeUserLockout
{
    public sealed record BulkChangeUserLockoutCommand(BulkUserIdsRequest BulkUserIdsRequest, bool Lock) : IBulkCommand;
}
