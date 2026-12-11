namespace PharmacyMS.Application.Features.Users.Common
{
    public sealed record UserDeletionState(int Id, int BranchId, bool IsDeleted);
}
