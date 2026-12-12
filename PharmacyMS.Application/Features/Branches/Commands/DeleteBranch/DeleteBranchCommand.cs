using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.DeleteBranch
{
    public sealed record DeleteBranchCommand(int BranchId) : ICommand;
}