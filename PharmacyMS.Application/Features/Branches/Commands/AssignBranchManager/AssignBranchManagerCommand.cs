using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;

namespace PharmacyMS.Application.Features.Branches.Commands.AssignBranchManager
{
    public sealed record AssignBranchManagerCommand(int BranchId, AssignBranchManagerRequest AssignBranchManagerRequest) : ICommand<BranchRowVersionResponse>;
}
