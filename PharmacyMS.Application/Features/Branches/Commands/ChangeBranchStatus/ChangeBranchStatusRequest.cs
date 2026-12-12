using PharmacyMS.Domain.Branches.Enums;

namespace PharmacyMS.Application.Features.Branches.Commands.ChangeBranchStatus
{
    public sealed record ChangeBranchStatusRequest(
        BranchStatus Status,
        byte[] RowVersion
    );
}
