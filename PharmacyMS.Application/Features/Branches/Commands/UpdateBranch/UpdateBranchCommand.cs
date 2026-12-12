using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.UpdateBranch
{
    public sealed record UpdateBranchCommand(int BranchId, UpdateBranchRequest UpdateBranchRequest) : ICommand;
}
