using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Queries.GetUserById
{
    public sealed record GetUserByIdResponse(
        int Id,
        string FullName,
        string? UserName,
        string? Email,
        string? PhoneNumber,
        GenderEnum Gender,
        DateOnly? DateOfBirth,
        DateOnly HireDate,
        string? ProfileImageUrl,
        int UserTypeId,
        string UserTypeName,
        int BranchId,
        string BranchName,
        bool IsActive
    );
}
