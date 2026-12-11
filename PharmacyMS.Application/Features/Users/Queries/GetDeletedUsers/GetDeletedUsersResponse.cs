using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Queries.GetDeletedUsers
{
    public sealed record GetDeletedUsersResponse(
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
        DateTimeOffset? DeletedOn,
        string? DeletedBy
    );
}
