using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Users.Common;

namespace PharmacyMS.Application.Features.Users.Commands.BulkChangeUserActivation
{
    public sealed record BulkChangeUserActivationCommand(BulkUserIdsRequest BulkUserIdsRequest, bool Activate) : IBulkCommand;
}
