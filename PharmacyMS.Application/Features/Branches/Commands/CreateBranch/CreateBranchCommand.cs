using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Commands.CreateBranch
{
    public sealed record CreateBranchCommand(CreateBranchRequest CreateBranchRequest) : ICommand<int>;
}
