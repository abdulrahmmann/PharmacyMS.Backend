using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Application.Features.Branches.Common;

namespace PharmacyMS.Application.Features.Branches.Commands.UnassignBranchManager
{
    public sealed record UnassignBranchManagerCommand(int BranchId, UnassignBranchManagerRequest UnassignBranchManagerRequest) : ICommand<BranchRowVersionResponse>;
}
