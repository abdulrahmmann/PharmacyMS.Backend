using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.AssignBranchManager
{
    public sealed record AssignBranchManagerCommand(int BranchId, AssignBranchManagerRequest AssignBranchManagerRequest) : ICommand;
}
