using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Queries.GetUsers
{
    public sealed record GetUsersResponse(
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
        bool IsActive
    );
}
