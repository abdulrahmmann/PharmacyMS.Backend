namespace PharmacyMS.Domain.Common.Bases
{
    public interface ILockoutEntity
    {
        DateTimeOffset? LockoutEnd { get; set; }
        bool LockoutEnabled { get; set; }
        int AccessFailedCount { get; set; }
    }
}
