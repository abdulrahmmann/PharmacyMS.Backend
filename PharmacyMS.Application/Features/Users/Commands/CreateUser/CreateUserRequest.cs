using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Commands.CreateUser
{
    public sealed record CreateUserRequest(
        string FullName,
        string Email,
        string Password,
        string? PhoneNumber,
        GenderEnum Gender,
        DateOnly? DateOfBirth,
        DateOnly? HireDate,
        string NationalId,
        Address Address,
        int UserTypeId,
        int BranchId
    );
}
