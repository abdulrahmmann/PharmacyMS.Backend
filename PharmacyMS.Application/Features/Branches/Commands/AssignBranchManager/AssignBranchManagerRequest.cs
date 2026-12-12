namespace PharmacyMS.Application.Features.Branches.Commands.AssignBranchManager
{
    public sealed record AssignBranchManagerRequest(
        int ManagerUserId,
        byte[] RowVersion
    );
}
