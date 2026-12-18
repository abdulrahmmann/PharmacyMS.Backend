using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Commands.UpdateUser
{
    public sealed record UpdateUserRequest(
        string FullName,
        string? PhoneNumber,
        GenderEnum Gender,
        DateOnly? DateOfBirth,
        DateOnly HireDate,
        DateOnly? TerminationDate,
        string? ProfileImageUrl,
        string NationalId,
        Address Address,
        int UserTypeId,
        int RoleId
    );
}
