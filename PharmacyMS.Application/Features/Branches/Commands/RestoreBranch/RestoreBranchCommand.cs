using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.RestoreBranch
{
    public sealed record RestoreBranchCommand(int BranchId) : ICommand;
}
