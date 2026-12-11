using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Queries.GetLockedUsers
{
    public sealed record GetLockedUsersResponse(
        int Id,
        string FullName,
        string? Email,
        string? PhoneNumber,
        GenderEnum Gender,
        DateOnly HireDate,
        string? ProfileImageUrl,
        int UserTypeId,
        string UserTypeName,
        int BranchId,
        string BranchName,
        bool IsActive,
        DateTimeOffset? LockoutEnd,
        bool IsManualLock,
        int AccessFailedCount
    );
}
