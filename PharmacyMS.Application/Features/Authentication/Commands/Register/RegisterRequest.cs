using PharmacyMS.Domain.Common.ValueObjects;
using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Authentication.Commands.Register
{
    public sealed record RegisterRequest(
        string FullName,
        string Email,
        string Password,
        string? PhoneNumber,
        GenderEnum Gender,
        DateOnly? DateOfBirth,
        string NationalId,
        Address Address,
        int UserTypeId,
        int? BranchId
    );
}