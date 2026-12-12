using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;

namespace PharmacyMS.Application.Features.Branches.Commands.UpdateBranch
{
    public sealed record UpdateBranchCommand(int BranchId, UpdateBranchRequest UpdateBranchRequest) : ICommand<BranchRowVersionResponse>;
}
