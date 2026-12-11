namespace PharmacyMS.Application.Features.Users.Common
{
    public sealed record UserRestoreState(int Id, int BranchId, int UserTypeId, bool IsDeleted);
}
