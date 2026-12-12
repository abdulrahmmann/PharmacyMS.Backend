using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.UnassignBranchManager
{
    public sealed record UnassignBranchManagerCommand(int BranchId, UnassignBranchManagerRequest UnassignBranchManagerRequest) : ICommand;
}
