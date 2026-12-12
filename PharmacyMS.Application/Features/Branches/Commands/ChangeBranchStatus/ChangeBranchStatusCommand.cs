using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;

namespace PharmacyMS.Application.Features.Branches.Commands.ChangeBranchStatus
{
    public sealed record ChangeBranchStatusCommand(int BranchId, ChangeBranchStatusRequest ChangeBranchStatusRequest) : ICommand<BranchRowVersionResponse>;
}
