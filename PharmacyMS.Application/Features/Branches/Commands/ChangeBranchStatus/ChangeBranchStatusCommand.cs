using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.ChangeBranchStatus
{
    public sealed record ChangeBranchStatusCommand(int BranchId, ChangeBranchStatusRequest ChangeBranchStatusRequest) : ICommand;
}
