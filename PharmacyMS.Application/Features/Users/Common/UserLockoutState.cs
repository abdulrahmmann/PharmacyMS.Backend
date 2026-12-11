namespace PharmacyMS.Application.Features.Users.Common
{
    public sealed record UserLockoutState(int Id, bool IsLockedOut);
}
